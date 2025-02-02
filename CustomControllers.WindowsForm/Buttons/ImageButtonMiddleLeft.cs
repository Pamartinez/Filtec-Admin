namespace CustomControllers.WindowsForm.Buttons
{
    public class ImageButtonMiddleLeft : RJButton
    {
        public ImageButtonMiddleLeft()
        {
            
            ImageAlign = ContentAlignment.MiddleLeft;
            Margin = new Padding(4);
            Padding = new Padding(11, 0, 0, 0);
            TabStop = false;
            UseVisualStyleBackColor = true;
        }
    }

    public class ImageButtonMiddleCenter : RJButton
    {
        public ImageButtonMiddleCenter()
        {

            ImageAlign = ContentAlignment.MiddleCenter;
            Margin = new Padding(4);
            Padding = new Padding(11, 0, 0, 0);
            TabStop = false;
            UseVisualStyleBackColor = true;
        }
    }
}
