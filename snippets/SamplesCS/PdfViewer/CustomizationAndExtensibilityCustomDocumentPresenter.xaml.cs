using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Fixed.Layout;
using System.Collections.Generic;
using Telerik.Windows.Documents.UI;
using Telerik.Windows.Documents.Fixed.UI.PointerHandlers;
using Telerik.Documents.Fixed.Model;
using System;
using Telerik.Windows.Documents.Fixed;
using Telerik.Documents.Fixed.Model.Navigation;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class CustomizationAndExtensibilityCustomDocumentPresenter : Window
    {
        private RadPdfViewer pdfViewer;

        public CustomizationAndExtensibilityCustomDocumentPresenter()
        {
            this.InitializeComponent();
            // >> radpdfviewer-customization-and-extensibility-custom-document-presenter-block_3-cs
            this.pdfViewer.RegisterPresenter("CustomPresenterName", new CustomSinglePagePresenter());
            // << radpdfviewer-customization-and-extensibility-custom-document-presenter-block_3-cs
        }

        // >> radpdfviewer-customization-and-extensibility-custom-document-presenter-block_1-cs
        public class SinglePageInfo : FixedPageLayoutInfo
        {
            public SinglePageInfo(Telerik.Documents.Fixed.Model.RadFixedPage page, System.Windows.Rect positionInView)
                : base(page, positionInView)
            {
                //...
            }
        }
        // << radpdfviewer-customization-and-extensibility-custom-document-presenter-block_1-cs

        // >> radpdfviewer-customization-and-extensibility-custom-document-presenter-block_2-cs
        public class SinglePageLayoutManager : PagesLayoutManagerBase
        {
            private SinglePageInfo visiblePage;
            private readonly List<SinglePageInfo> pageLayoutInfos;

            public SinglePageLayoutManager(IFixedDocumentPresenter presenter)
                : base(presenter)
            {
                this.pageLayoutInfos = new List<SinglePageInfo>();
            }

            protected override List<FixedPageLayoutInfo> GetPagesLayoutInfos()
            {
                List<FixedPageLayoutInfo> result = new List<FixedPageLayoutInfo>();
                foreach (var info in this.pageLayoutInfos)
                {
                    result.Add(info);
                }

                return result;
            }

            public override void Release()
            {
                // Release pageLayoutInfos here.
            }

            public override void UpdateLayout(Size viewportSize)
            {
                // Update pageLayoutInfos here.
            }
        }
        // << radpdfviewer-customization-and-extensibility-custom-document-presenter-block_2-cs

        public class CustomSinglePagePresenter : IFixedDocumentPresenter
        {
            public IFixedDocumentViewer Owner => throw new NotImplementedException();

            public PointerHandlersController PointerHandlersController => throw new NotImplementedException();

            public RadFixedPage CurrentPage => throw new NotImplementedException();

            public event EventHandler<CurrentPageChangedEventArgs> CurrentPageChanged;

            public bool GetLocationFromViewPoint(Point viewPoint, out RadFixedPage page, out Point location)
            {
                throw new NotImplementedException();
            }

            public bool GetViewPointFromLocation(RadFixedPage page, Point location, out Point viewPoint)
            {
                throw new NotImplementedException();
            }

            public void GoToDestination(Destination destination)
            {
                throw new NotImplementedException();
            }

            public void GoToPage(int pageNo)
            {
                throw new NotImplementedException();
            }

            public void HideSelectionMarkers()
            {
                throw new NotImplementedException();
            }

            public void Initialize(IFixedDocumentViewer owner)
            {
                throw new NotImplementedException();
            }

            public void Initialize(IFixedDocumentViewer owner, IFixedDocumentPresenter presenter)
            {
                throw new NotImplementedException();
            }

            public void InvalidateArrange()
            {
                throw new NotImplementedException();
            }

            public void InvalidateMeasure()
            {
                throw new NotImplementedException();
            }

            public void PageDown()
            {
                throw new NotImplementedException();
            }

            public void PageUp()
            {
                throw new NotImplementedException();
            }

            public void Release()
            {
                throw new NotImplementedException();
            }

            public void ShowSelectionMarkers()
            {
                throw new NotImplementedException();
            }

            public void UpdatePresenterLayout()
            {
                throw new NotImplementedException();
            }
        }
    }
}