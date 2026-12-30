using System.Collections;
using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    // Forest memory. No effect on inventory, trade, or the ledger.
    public sealed class FifthLamp : MonoBehaviour
    {
        private static readonly int[] Trail={0,1,2,4,3};
        private readonly SpriteRenderer[] lights=new SpriteRenderer[5];
        private int cursor;
        private int day;
        private float swingUntil,hideAt;
        private Canvas subtitle;
        private Text caption;
        public int Count=>cursor;
        private bool Morning=>SeaNow.Hour>=6 && SeaNow.Hour<12 && !SeaNow.Danger &&
            (SeaNow.Sky==SkyKind.ThinFog || SeaNow.Sky==SkyKind.ThickFog);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded-=Enter;
            SceneManager.sceneLoaded+=Enter;
            Enter(SceneManager.GetActiveScene(),LoadSceneMode.Single);
        }

        private static void Enter(Scene scene,LoadSceneMode mode)
        {
            if(scene.name!="ForestZone") return;
            var root=new GameObject("QuarryLamps");
            SceneManager.MoveGameObjectToScene(root,scene);
            root.AddComponent<FifthLamp>();
        }

        private void Update()
        {
            if(!lights[0])
            {
                var forest=FindFirstObjectByType<ForestScenery>();
                if(!forest || forest.gameObject.scene!=gameObject.scene) return;
                transform.position=forest.transform.position;
                for(int j=0;j<Trail.Length;j++)
                {
                    int i=j;
                    Vector2 at=ForestScenery.Forks[Trail[i]].At;
                    var spot=SeaSpot.Put(transform,"FogLamp"+i,at,"The Listening Quarry",2.2f,16,
                        ()=>Morning && cursor<5 && !MineralRoom.Live,()=>Listen(i),1.45f);
                    var glow=new GameObject("Glow").AddComponent<SpriteRenderer>();
                    glow.transform.SetParent(spot.transform,false);
                    glow.transform.localPosition=Vector3.up*1.4f;
                    glow.sprite=MineralRoom.Plate("QuarryGlow");
                    glow.sortingOrder=30;
                    lights[i]=glow;
                }
            }
            bool visible=Morning && !MineralRoom.Live;
            if(day!=SeaSaveBridge.Day){day=SeaSaveBridge.Day;cursor=0;}
            if(subtitle) subtitle.enabled=visible && Time.time<hideAt;
            for(int i=0;i<5;i++)
            {
                var light=lights[i];
                light.enabled=visible;
                if(!visible) continue;
                light.color=i<cursor?new Color(.47f,.77f,1,.63f):Color.white;
                float angle=i==0 && Time.time<swingUntil?16f:4f;
                light.transform.localRotation=Quaternion.Euler(0,0,angle*Mathf.Sin(i+Time.time*4));
            }
        }

        private void Listen(int i)
        {
            if(!Morning || cursor==5) return;
            if(i!=cursor)
            {
                cursor=0;
                swingUntil=Time.time+2;
                SoundHost.Noise("step_stone",.65f);
                Show("Back at the first lamp.");
                return;
            }
            cursor++;
            float side=cursor<5?Mathf.Sign(lights[cursor].transform.position.x-lights[i].transform.position.x):0;
            StartCoroutine(Stone(i,side));
            Show(cursor==5?"I stopped walking. The hammer didn’t.":cursor+" / 5");
        }

        private IEnumerator Stone(int i,float side)
        {
            SoundHost.Noise("hammer",.7f,1.15f,.6f*side);
            yield return new WaitForSeconds(.22f);
            if(!Morning) yield break;
            SoundHost.Noise("mine",.45f,.65f,.7f*side);
            for(int j=0;j<6;j++) StartCoroutine(Chip(lights[i].transform.position,side,j));
        }

        private IEnumerator Chip(Vector3 start,float side,int i)
        {
            var chip=new GameObject("FallingStone").AddComponent<SpriteRenderer>();
            chip.transform.SetParent(transform,false);
            chip.sprite=MineralRoom.Plate("QuarryChip");
            chip.sortingOrder=31;
            for(float t=0;t<.52f;t+=Time.deltaTime)
            {
                chip.transform.position=start+new Vector3(side*(.32f+t*(1+i*.42f)),i*.055f-6*t*t,0);
                yield return null;
            }
            Destroy(chip.gameObject);
        }

        private void Show(string line)
        {
            if(!subtitle)
            {
                subtitle=Overlay(transform,"QuarryCaption",12500);
                var root=Node(subtitle.transform,"Memory");
                root.anchorMin=root.anchorMax=root.pivot=new Vector2(.5f,0);
                root.anchoredPosition=Vector2.up*145;
                root.sizeDelta=new Vector2(1040,92);
                At(Frame(root,"Stone",Skin.Night),0,0,1040,92);
                caption=Label(root,"QuarryLine","",32,Cream,TextAnchor.MiddleCenter);
                At(caption,18,0,1004,92);
                var ray=subtitle.GetComponent<GraphicRaycaster>();
                if(ray) ray.enabled=false;
            }
            subtitle.enabled=true;
            caption.text=GameLanguage.Say(line);
            hideAt=Time.time+3;
        }
    }
}
