using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class InputKeyLabelBridgeTests
    {
        [Test]
        public void GetInteractKeyLabel_Keyboard_E_And_F()
        {
            Assert.AreEqual("[E]", InputKeyLabelBridge.GetInteractKeyLabel("E", InputKeyLabelBridge.InteractionInputDevice.Keyboard));
            Assert.AreEqual("[F]", InputKeyLabelBridge.GetInteractKeyLabel("F", InputKeyLabelBridge.InteractionInputDevice.Keyboard));
        }

        [Test]
        public void GetInteractKeyLabel_Controller_MapsEToA_FToX()
        {
            Assert.AreEqual("[A]", InputKeyLabelBridge.GetInteractKeyLabel("E", InputKeyLabelBridge.InteractionInputDevice.Controller));
            Assert.AreEqual("[X]", InputKeyLabelBridge.GetInteractKeyLabel("F", InputKeyLabelBridge.InteractionInputDevice.Controller));
            Assert.AreEqual("[Y]", InputKeyLabelBridge.GetInteractKeyLabel("H", InputKeyLabelBridge.InteractionInputDevice.Controller));
        }
    }
}
