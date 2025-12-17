namespace MediaPickerCrashes
{
  public partial class MainPage : ContentPage
  {
    public MainPage()
    {
      InitializeComponent();
    }

    private async void OnButtonClicked(object sender, EventArgs e)
    {
      var result = await MediaPicker.Default.CapturePhotoAsync();
      if (result is not null)
      {
        image.Source = ImageSource.FromFile(result.FullPath);
      }
    }
  }
}
