using GeoDraw.Core.Services;

namespace GeoDraw.Android
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnLineClicked(object sender, EventArgs e)
        {
            canvas.SetCurrentTool("Line");
        }

        private void OnRectangleClicked(object sender, EventArgs e)
        {
            canvas.SetCurrentTool("Rectangle");
        }

        private void OnCircleClicked(object sender, EventArgs e)
        {
            canvas.SetCurrentTool("Circle");
        }

        private void OnGroupClicked(object sender, EventArgs e)
        {
            canvas.GroupSelectedShapes();
        }

        private void OnUngroupClicked(object sender, EventArgs e)
        {
            canvas.UngroupSelectedShapes();
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            try
            {
                var filePath = Path.Combine(FileSystem.AppDataDirectory, "scene.geo");
                SceneSerializer.SaveScene(canvas.GetShapes(), filePath);
                await DisplayAlertAsync("Success", "Scene saved!", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"Save failed: {ex.Message}", "OK");
            }
        }

        private async void OnLoadClicked(object sender, EventArgs e)
        {
            try
            {
                var filePath = Path.Combine(FileSystem.AppDataDirectory, "scene.geo");
                if (File.Exists(filePath))
                {
                    var shapes = SceneSerializer.LoadScene(filePath);
                    canvas.SetShapes(shapes);
                    await DisplayAlertAsync("Success", "Scene loaded!", "OK");
                }
                else
                {
                    await DisplayAlertAsync("Info", "No saved scene found", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"Load failed: {ex.Message}", "OK");
            }
        }

        private void OnClearClicked(object sender, EventArgs e)
        {
            canvas.ClearShapes();
        }
    }
}