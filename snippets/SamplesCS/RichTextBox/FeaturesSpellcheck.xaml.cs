using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Telerik.Windows.Documents.Proofing;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesSpellcheck : Window
    {
        public FeaturesSpellcheck()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        // >> radrichtextbox-features-spellcheck-block_1-cs
        private void LoadDictionary(Stream tdfFileStream)
        {
            RadDictionary dictionary = new RadDictionary();
            dictionary.Load(tdfFileStream);
            ((DocumentSpellChecker)this.radRichTextBox.SpellChecker).AddDictionary(dictionary, CultureInfo.InvariantCulture);
        }
        // << radrichtextbox-features-spellcheck-block_1-cs

        private void LoadWords(Stream stream)
        {
            // >> radrichtextbox-features-spellcheck-block_3-cs
            RadWordsDictionary dictionary = new RadWordsDictionary();
            dictionary.Load(stream);
            // << radrichtextbox-features-spellcheck-block_3-cs
        }

        private void LoadWords()
        {
            // >> radrichtextbox-features-spellcheck-block_5-cs
            List<string> words = new List<string>();
            words.Add("Test");
            words.Add("Teacher");
            words.Add("Sister");

            RadWordsDictionary dictionary = new RadWordsDictionary();
            dictionary.Load(words);
            // << radrichtextbox-features-spellcheck-block_5-cs
        }

        // >> radrichtextbox-features-spellcheck-block_7-cs
        private void CreateCustomDictionary()
        {
            RadIsolatedStorageCustomDictionary dictionary = new RadIsolatedStorageCustomDictionary(IsolatedStorageScope.Site, "CustomDictionary.txt");
            DocumentSpellChecker spellchecker = new DocumentSpellChecker(dictionary);
            this.radRichTextBox.SpellChecker = spellchecker;
        }
        // << radrichtextbox-features-spellcheck-block_7-cs

        private void AddWord()
        {
            // >> radrichtextbox-features-spellcheck-block_9-cs
            this.radRichTextBox.SpellChecker.AddWord("RadRichTextBox", CultureInfo.InvariantCulture);
            // << radrichtextbox-features-spellcheck-block_9-cs
        }

        // >> radrichtextbox-features-spellcheck-block_11-cs
        private void LoadDictionaryWithCulture(Stream tdfFileStream)
        {
            RadDictionary dictionary = new RadDictionary();
            dictionary.Load(tdfFileStream);
            ((DocumentSpellChecker)this.radRichTextBox.SpellChecker).AddDictionary(dictionary, new CultureInfo("de-DE"));
        }
        // << radrichtextbox-features-spellcheck-block_11-cs

    }
}