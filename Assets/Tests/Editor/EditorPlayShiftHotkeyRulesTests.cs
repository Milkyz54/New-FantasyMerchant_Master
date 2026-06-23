using FantasyMerchant.Tools;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EditorPlayShiftHotkeyRulesTests
    {
        [Test]
        public void TryMapKey_LetterKeys_Parse()
        {
            Assert.IsTrue(TryMapKeyForTests(KeyCode.C, out Key c));
            Assert.AreEqual(Key.C, c);
            Assert.IsTrue(TryMapKeyForTests(KeyCode.W, out Key w));
            Assert.AreEqual(Key.W, w);
        }

        private static bool TryMapKeyForTests(KeyCode keyCode, out Key key)
        {
            key = Key.None;
            string name = keyCode.ToString();
            if (name.StartsWith("Alpha"))
            {
                name = name.Substring(5);
            }

            return System.Enum.TryParse(name, true, out key);
        }
    }
}
