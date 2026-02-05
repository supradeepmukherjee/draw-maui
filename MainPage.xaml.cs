using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Core.Views;
using CommunityToolkit.Maui.Views;
using System.Collections.ObjectModel;

namespace draw_maui
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<IDrawingLine> Lines { get; set; } = [];
        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        private async void Save(object sender, EventArgs e)
        {
            var stream = await DrawingView.GetImageStream(ImageLineOptions.JustLines(Lines, new Size(400,200), Colors.White.AsPaint()));
            img.Source = ImageSource.FromStream(() => stream);
        }

        private void Clear(object sender, EventArgs e)
        {
            Lines.Clear();
        }

        private async Task DrawingView_DrawingLineCompleted(object sender, DrawingLineCompletedEventArgs e)
        {
            var stream = await e.LastDrawingLine.GetImageStream(400, 200, Colors.Blue.AsPaint(), CancellationToken.None);
            img.Source = ImageSource.FromStream(() => stream);
        }
    }
}