using System.Collections;
using System.Linq;
using FantasyMerchant.House;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    public sealed class DebtLampPlayModeTests
    {
        [UnityTest]
        public IEnumerator AllCatalogLampsKeepTheirBodiesAndSwitchOnlyLight()
        {
            var catalog=JsonUtility.FromJson<FurnitureDefinitionRoot>(
                Resources.Load<TextAsset>("Data/HouseFurnitureData").text);
            var lamps=catalog.furniture.Where(row=>row.autoLamp).ToArray();
            Assert.IsTrue(lamps.Any(row=>row.id=="PEARL_01"));
            var root=new GameObject("LampTest");
            try
            {
                foreach(var row in lamps)
                {
                    var go=new GameObject(row.id,typeof(SpriteRenderer),typeof(BoxCollider2D));
                    go.transform.SetParent(root.transform);
                    var controller=go.AddComponent<LampAutoController>();
                    controller.Configure(row.id);
                    Assert.IsNotNull(WorldArt.StandAt(go,"furn_"+row.id,Vector2.zero),row.id);
                }
                yield return null;
                yield return null;
                for(int step=0;step<3;step++)
                {
                    foreach(Transform go in root.transform)
                    {
                        var skin=WorldArtSkin.Of(go.gameObject);
                        Assert.IsTrue(skin.Picture.enabled && skin.Picture.sprite,go.name);
                        Assert.AreEqual(step==1,skin.Picture.transform.Find("Light")!=null,go.name);
                        Assert.AreEqual(step==1,skin.Picture.color.r>.9f,go.name);
                        if(step!=2) go.GetComponent<LampAutoController>().ToggleManual();
                    }
                    yield return null;
                    yield return null;
                }
            }
            finally { Object.Destroy(root); }
        }
    }
}
