using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToHowtoBindTreeviewWpf : Window
    {
        public HowToHowtoBindTreeviewWpf()
        {
            this.InitializeComponent();
        }



        // >> radtreeview-how-to-howto-bind-treeview-wpf-block_7-cs
        public enum Category
        {
            Amphibians,
            Bears,
            Canines,
            Spiders,
            Primates,
            BigCats
        }
        // << radtreeview-how-to-howto-bind-treeview-wpf-block_7-cs
        class Wrapeer
        {

            // >> radtreeview-how-to-howto-bind-treeview-wpf-block_9-cs
            public class Animal
            {
                public Animal(string name, Category category)
                {
                    this.Name = name;
                    this.Category = category;
                }
                public string Name
                {
                    get;
                    set;
                }
                public Category Category
                {
                    get;
                    set;
                }
                public IEnumerable<Animal> AnimalList
                {
                    get
                    {
                        List<Animal> animalList = new List<Animal>();
                        animalList.Add(new Animal("California Newt", Category.Amphibians));
                        animalList.Add(new Animal("Giant Panda", Category.Bears));
                        animalList.Add(new Animal("Coyote", Category.Canines));
                        animalList.Add(new Animal("Golden Silk Spader", Category.Spiders));
                        animalList.Add(new Animal("Mandrill", Category.Primates));
                        animalList.Add(new Animal("Black Bear", Category.Bears));
                        animalList.Add(new Animal("Jaguar", Category.BigCats));
                        animalList.Add(new Animal("Bornean Gibbon", Category.Primates));
                        animalList.Add(new Animal("African Wildcat", Category.BigCats));
                        animalList.Add(new Animal("Artic Fox", Category.Canines));
                        animalList.Add(new Animal("Tomato Frog", Category.Amphibians));
                        animalList.Add(new Animal("Grizzly Bear", Category.Bears));
                        animalList.Add(new Animal("Dingo", Category.Canines));
                        animalList.Add(new Animal("Gorilla", Category.Primates));
                        animalList.Add(new Animal("Green Tree Frog", Category.Amphibians));
                        animalList.Add(new Animal("Bald Vakari", Category.Primates));
                        animalList.Add(new Animal("Polar Bear", Category.Bears));
                        animalList.Add(new Animal("Black Widow Spider", Category.Spiders));
                        animalList.Add(new Animal("Bat-Eared Fox", Category.Canines));
                        animalList.Add(new Animal("Cheetah", Category.BigCats));
                        return animalList.AsEnumerable();
                    }
                }
            }
        }
        // << radtreeview-how-to-howto-bind-treeview-wpf-block_9-cs
    }
    // >> radtreeview-how-to-howto-bind-treeview-wpf-block_5-cs
    public class Animal
    {
        public Animal(string name, Category category)
        {
            this.Name = name;
            this.Category = category;
        }
        public Animal()
        {
        }
        public string Name
        {
            get;
            set;
        }
        public Category Category
        {
            get;
            set;
        }
    }
    // << radtreeview-how-to-howto-bind-treeview-wpf-block_5-cs
}