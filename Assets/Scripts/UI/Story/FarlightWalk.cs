using FantasyMerchant.World;
using FantasyMerchant.Story;
using FantasyMerchant.Sounds;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class FarlightScene
    {
        private const float StreetZoom=.75f;
        // Indexed like Homes, with a placeholder at the study. The three quay homes overlook the river.
        private static readonly int[] HomeStyle={0,1,2,3,2,2,2,3,0,0,1,1,3,0,2,0,3,0,1,0,1,2,2,3,3,0,1,0,1,2,3};
        private const int LanternTarget=23;
        private static int HomeId(int index) => index<14 ? 9+index : 10+index;
        private static readonly Vector2[] Doors={
            new(480,190),new(240,190),new(120,430),new(360,430),
            new(600,430),new(840,430),new(720,190),new(405,248)
        };
        private Vector2 street=new(466,230), inside;
        private int room=-1, target=-2;
        private RectTransform view, pin;
        private Image walker;
        private Button hint;
        /// <summary>Whoever is out now; they can change places in the town.</summary>
        private static string costume=>FantasyMerchant.World.WorldArtCatalog.Hero(FantasyMerchant.Hero.HeroStatsAndRingsRules.ActiveId);
        private float steps;

        private void Explore()
        {
            if(town && room<0) { Outside(); return; }
            ResetPage();
            moving=true;
            target=-2;
            bool outdoors=room<0;
            ClearView();
            view=Node(stage,"Market");
            overlay.SetAsLastSibling();
            At(view,0,0,outdoors?Width*4:1920,outdoors?Height*4:1080);
            int key=room==Study?7:room>=9?8+HomeStyle[room-(room>LanternTarget?10:9)]:room;
            Sprite background=outdoors?WorldArt.Get("plumVale"):QuayWoodwork.Get(key);
            scenery=Icon(view,"Street",background);
            Stretch(scenery.rectTransform);
            if(outdoors)
            {
                view.localScale=Vector3.one*StreetZoom;
                Passers();
                Streetscape();
                At(Icon(view,"Jun",Portrait(7)),1552+Origin.x*4,808+Origin.y*4,136,184);
                At(Icon(view,"Coach",DebtPictures.Get(4)),1980+Origin.x*4,806+Origin.y*4,288,176);
                At(Frame(overlay,"MapFrame",Skin.Night),1540,14,355,245);
                At(Icon(overlay,"Minimap",background),1557,64,320,142);
                pin=At(Box(overlay,"Position",Color.white),0,0,19,19);
                At(Box(pin,"Heart",new Color(.95f,.14f,.09f)),3,3,13,13);
                PressAt("Riverside","Plumhollow",1570,855,315,90,Riverside,Skin.Blue);
                PressAt("Home","Return home",1570,959,315,90,()=>Launch(true),Skin.Green);
                At(Frame(overlay,"Nameplate",Skin.Night),532,14,844,82);
                At(Label(overlay,"Town","Plumhollow  /  Farlight Market",36,Cream,TextAnchor.MiddleCenter),540,14,828,82);
            }
            else
            {
                pin=null;
                Furnish(key);
                PressAt("Exit","Back",1640,957,245,86,LeaveShop,Skin.Blue);
            }
            walker=Icon(view,"Walker",rider);
            At(Frame(overlay,"Clock",Skin.Night),15,14,229,82);
            timeLabel=Label(overlay,"Time",clock.CurrentHour+":00",37,Cream,TextAnchor.MiddleCenter);
            At(timeLabel,15,14,229,82);
            RoadActions();
            RenderWalk();
        }

        private void ClearView()
        {
            if(!view) return;
            view.gameObject.SetActive(false);
            Destroy(view.gameObject);
            view=null;
        }

        private static bool OnStreet(Vector2 pos)
        {
            if(OutsideMarket(pos)) return true;
            if(pos.x<62 || pos.x>898 || pos.y<184 || pos.y>494) return false;
            if((pos-Doors[7]).sqrMagnitude<225 || (pos.y>232 && pos.y<265 && pos.x>497 && pos.x<562)) return false;
            return pos.y<=255 || pos.y>=424 || Mathf.Abs(pos.x-480)<=23 ||
                   Mathf.Abs(pos.x-240)<=23 || Mathf.Abs(pos.x-720)<=23;
        }

        private static bool InteriorFree(int id,Vector2 p)
        {
            if(id==Study) return true;
            return !Touches(p,id<7 ? new Vector2(202,166) : new Vector2(176,176));
        }

        private void Step(Vector2 delta)
        {
            if(delta.sqrMagnitude>16)
            {
                int n=Mathf.CeilToInt(delta.magnitude/4);
                for(int i=0;i<n;i++) Step(delta/n);
                return;
            }
            if(room>=0)
            {
                var next=inside+delta;
                next.x=Mathf.Clamp(next.x,room<9?194:175,room<9?286:305);
                next.y=Mathf.Clamp(next.y,155,237);
                if(InteriorFree(room,new Vector2(next.x,inside.y))) inside.x=next.x;
                if(InteriorFree(room,new Vector2(inside.x,next.y))) inside.y=next.y;
                return;
            }
            if(Free(street+new Vector2(delta.x,0))) street.x+=delta.x;
            if(Free(street+new Vector2(0,delta.y))) street.y+=delta.y;
        }

        private void Walk(float dt)
        {
            if(room<0) { Stroll(); Atmosphere(); }
            Vector2 axis=new(ShortcutKeys.Axis("Horizontal",KeyCode.A,KeyCode.D,"left","right"),
                -ShortcutKeys.Axis("Vertical",KeyCode.S,KeyCode.W,"down","up"));
            if(axis.sqrMagnitude>.001f)
            {
                float distance=105*Mathf.Min(.09f,dt)*(room<0?streetSpeed:1f);
                if(room<0 && (int)((steps+distance)/20)!=(int)(steps/20))
                    SoundHost.Noise(Mathf.Abs(street.x+Origin.x-556)<130?"step_wood":"step_stone",.36f);
                steps+=distance;
                float before=street.x;
                Step(Vector2.ClampMagnitude(axis,1)*distance);
                if(room<0 && !Road.Open(world.Day) &&
                    before<873 && street.x>=873 && street.y>=184 && street.y<=255)
                {
                    if(Road.Available(book,PlumBeat.Tea)) Tea();
                    else StartCoroutine(ThreeSteps());
                    return;
                }
                if(axis.x!=0) walker.rectTransform.localScale=new Vector3(Mathf.Sign(axis.x),1,1);
                string frame=costume+"_walk-"+((int)(steps/6)%8);
                if(!WorldArt.Has(frame)) frame=costume+"-"+(1+(int)(steps/9)%2);
                if(WorldArt.Has(frame)) walker.sprite=WorldArt.Get(frame);
                RenderWalk();
            }
            else walker.sprite=rider;
            if(ShortcutKeys.Down(KeyCode.E)) UseNearby();
        }

        private void RenderWalk()
        {
            var pos=room<0?street:inside;
            int near=-1;
            if(room<0)
            {
                float x=Mathf.Clamp(pos.x+Origin.x-240/StreetZoom,0,Width-480/StreetZoom);
                float y=Mathf.Clamp(pos.y+Origin.y-200/StreetZoom,0,Height-270/StreetZoom);
                view.anchoredPosition=new Vector2(-Mathf.Round(x*4*StreetZoom),Mathf.Round(y*4*StreetZoom));
                pin.anchoredPosition=new Vector2(1548+(pos.x+Origin.x)*320/Width,-55-(pos.y+Origin.y)*142/Height);
                if(Vector2.Distance(pos,new Vector2(856,199))<=32 && Road.Available(book,PlumBeat.Lantern)) near=LanternTarget;
                for(int i=0;i<Homes.Length;i++)
                    if(Vector2.Distance(pos+Origin,Homes[i])<=34) near=HomeId(i);
                for(int i=0;i<Doors.Length;i++)
                    if((Doors[i]-pos).sqrMagnitude<=36*36) near=i;
            }
            else if(room<9 && Vector2.Distance(pos,new Vector2(240,145))<=45) near=room;
            else if(Mathf.Abs(pos.x-240)<35 && pos.y>=220) near=8;
            if(room<0) pos+=Origin;
            At(walker,Mathf.Round(pos.x)*4-68,Mathf.Round(pos.y)*4-174,136,184);
            walker.rectTransform.pivot=new Vector2(.5f,.5f);
            walker.rectTransform.anchoredPosition+=new Vector2(68,-92);
            if(target==near) return;
            target=near;
            if(hint) { hint.gameObject.SetActive(false); Destroy(hint.gameObject); }
            if(near<0) return;
            string action=near==LanternTarget?"Last lantern":near==Study?"Records":near==8?"Back":near>=9?"Residence":People[near];
            hint=PressAt(near==8?"Leave":room>=0 || near==7?"Meet"+near:"Enter"+near,
                action,773,950,420,93,UseNearby,Skin.Plum);
            At(Label(hint.transform,"Key",ShortcutKeys.Label("E"),29,Cream,TextAnchor.MiddleCenter),5,2,65,85);
        }

        private void UseNearby()
        {
            if(!moving || target<0 || !world || world.Danger || ErrorModalController.IsVisible) return;
            if(target==LanternTarget) InspectRoad(PlumBeat.Lantern);
            else if(target==8) LeaveShop();
            else if(room>=0 || target==7) Talk(target);
            else
            {
                room=target;
                inside=new Vector2(240,209);
                SoundHost.Noise("plum_eaves",.66f);
                Explore();
            }
        }

        private void LeaveShop()
        {
            room=-1;
            SoundHost.Noise("plum_block",.6f);
            Explore();
        }
    }
}
