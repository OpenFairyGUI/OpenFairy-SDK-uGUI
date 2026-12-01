using System.IO;
using NUnit.Framework;
using Schema = OpenFairy.UGUI.Editor.Schema;

namespace OpenFairy.UGUI.Tests
{
    public class ComponentSchemaTests
    {
        [TestCase("", true)]
        [TestCase(" layout='column'", true)]
        [TestCase(" layout='row'", true)]
        [TestCase(" layout='flow_hz'", false)]
        [TestCase(" layout='flow_vt'", false)]
        [TestCase(" layout='pagination'", false)]
        public void List_item_sizing_uses_layout_default_unless_explicit(string layout, bool expectedDefault)
        {
            var file = Path.GetTempFileName();
            try
            {
                File.WriteAllText(file, $"<component><displayList><list{layout}/>" +
                    $"<list autoItemSize='true'{layout}/><list{layout} autoItemSize='false'/>" +
                    "</displayList></component>");
                var lists = Schema.Component.Load(file).DisplayList;
                Assert.That(lists[0].AutoItemSize, Is.EqualTo(expectedDefault));
                Assert.That(lists[1].AutoItemSize, Is.True);
                Assert.That(lists[2].AutoItemSize, Is.False);
            }
            finally { File.Delete(file); }
        }

        [TestCase("", true)]
        [TestCase(" opaque='false'", false)]
        public void Components_are_opaque_unless_authored_otherwise(string attribute, bool opaque)
        {
            var file = Path.GetTempFileName();
            try
            {
                File.WriteAllText(file, "<component size='100,100' extention='Button'" + attribute + "><Button downEffect='scale' downEffectValue='0.9'/></component>");
                var xml = Schema.Component.Load(file);
                Assert.That(xml.Opaque, Is.EqualTo(opaque));
                Assert.That(xml.Button.DownEffect, Is.EqualTo(ButtonDownEffect.Scale));
                Assert.That(xml.Button.DownEffectValue, Is.EqualTo(.9f));
            }
            finally { File.Delete(file); }
        }
    }
}
