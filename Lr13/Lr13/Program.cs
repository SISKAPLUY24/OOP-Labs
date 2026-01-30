using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace LabSerializationFixed
{
    // =====================================================================
    // Классы фигур
    // =====================================================================
    [Serializable]
    public class Circle
    {
        public double Radius { get; set; }

        // Поле, которое не будет сериализоваться
        [XmlIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public string SecretValue { get; set; }

        public override string ToString() => $"Circle: Radius={Radius}, Secret={SecretValue}";
    }

    // =====================================================================
    // Класс Checkbox с композицией: Icon
    // =====================================================================
    [Serializable]
    public class Checkbox
    {
        public string Id { get; set; }
        public bool Checked { get; set; }
        public Circle Icon { get; set; }

        [XmlIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public string SecretValue { get; set; }

        public override string ToString() => $"Checkbox: Id={Id}, Checked={Checked}, Icon=[{Icon}], Secret={SecretValue}";
    }

    // =====================================================================
    // Интерфейс сериализатора
    // =====================================================================
    public interface ISerializer
    {
        void Serialize<T>(T obj, string path);
        T Deserialize<T>(string path);
    }

    // =====================================================================
    // XML сериализатор
    // =====================================================================
    public class XmlSerializerImpl : ISerializer
    {
        public void Serialize<T>(T obj, string path)
        {
            var xs = new XmlSerializer(typeof(T));
            using var sw = new StreamWriter(path);
            xs.Serialize(sw, obj);
        }

        public T Deserialize<T>(string path)
        {
            var xs = new XmlSerializer(typeof(T));
            using var sr = new StreamReader(path);
            return (T)xs.Deserialize(sr);
        }
    }

    // =====================================================================
    // JSON сериализатор
    // =====================================================================
    public class JsonSerializerImpl : ISerializer
    {
        private static JsonSerializerOptions opt = new JsonSerializerOptions { WriteIndented = true };

        public void Serialize<T>(T obj, string path)
        {
            string json = JsonSerializer.Serialize(obj, opt);
            File.WriteAllText(path, json);
        }

        public T Deserialize<T>(string path)
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json, opt);
        }
    }

    // =====================================================================
    // MAIN
    // =====================================================================
    class Program
    {
        static void Main()
        {
            Directory.CreateDirectory("out");

            // -------------------------
            // Объект Checkbox с Icon
            // -------------------------
            var checkbox = new Checkbox
            {
                Id = "chk1",
                Checked = true,
                Icon = new Circle { Radius = 5, SecretValue = "HiddenCircle" },
                SecretValue = "HiddenCheckbox"
            };

            // -------------------------
            // Список сериализаторов
            // -------------------------
            List<ISerializer> serializers = new List<ISerializer>
            {
                new XmlSerializerImpl(),
                new JsonSerializerImpl()
            };

            // -------------------------
            // Сериализация одиночного объекта
            // -------------------------
            foreach (var ser in serializers)
            {
                string path = $"out/checkbox_{ser.GetType().Name}.txt";
                ser.Serialize(checkbox, path);
                var restored = ser.Deserialize<Checkbox>(path);
                Console.WriteLine($"[{ser.GetType().Name}] {restored}");
            }

            // -------------------------
            // Коллекция объектов
            // -------------------------
            var list = new List<Checkbox>
            {
                checkbox,
                new Checkbox { Id="chk2", Checked=false, Icon=new Circle{Radius=2}, SecretValue="Secret2"}
            };

            foreach (var ser in serializers)
            {
                string path = $"out/list_{ser.GetType().Name}.txt";
                ser.Serialize(list, path);
                var restoredList = ser.Deserialize<List<Checkbox>>(path);
                Console.WriteLine($"\n[{ser.GetType().Name}] Список десериализованных объектов:");
                restoredList.ForEach(x => Console.WriteLine(x));
            }

            // -------------------------
            // XPath
            // -------------------------
            Console.WriteLine("\n=== XPath ===");
            var doc = new XmlDocument();
            doc.Load("out/checkbox_XmlSerializerImpl.txt");
            XmlNode radiusNode = doc.SelectSingleNode("/Checkbox/Icon/Radius");
            Console.WriteLine("XPath /Checkbox/Icon/Radius = " + radiusNode?.InnerText);

            XmlNode idNode = doc.SelectSingleNode("/Checkbox/Id");
            Console.WriteLine("XPath /Checkbox/Id = " + idNode?.InnerText);

            // -------------------------
            // LINQ to XML
            // -------------------------
            Console.WriteLine("\n=== LINQ to XML ===");
            var xdoc = XDocument.Load("out/list_XmlSerializerImpl.txt");
            var checkedBoxes = xdoc.Descendants("Checkbox").Where(x => (bool)x.Element("Checked"));
            Console.WriteLine("Список отмеченных чекбоксов:");
            foreach (var x in checkedBoxes)
                Console.WriteLine(x.Element("Id").Value);
        }
    }
}
