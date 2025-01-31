namespace CustomControllers.WindowsForm.Buttons
{
    public class ImageButton : RJButton
    {
        public ImageButton()
        {
            
            ImageAlign = ContentAlignment.MiddleLeft;
            Margin = new Padding(4);
            Padding = new Padding(11, 0, 0, 0);
            TabStop = false;
            UseVisualStyleBackColor = true;
        }
    }
}
