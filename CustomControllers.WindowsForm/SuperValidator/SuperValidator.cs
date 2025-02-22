using System.ComponentModel;

namespace CustomControllers.WindowsForm.SuperValidator;


[ToolboxBitmap(@"SuperValidator.ico")]
[ToolboxItem(true)]
public partial class SuperValidator : Component, ISupportInitialize
{
    private ErrorProvider errorProvider;
    //private Highlighter highlighter;
    private readonly IContainer container;

    public SuperValidator(IContainer container)
    {
        container?.Add(this);
        this.container = container;
        InitializeComponents();
    }

    //[Description("Highlighter component that is used to highlight validation errors.")]
    //[Category("Appearance")]
    //[DefaultValue(null)]
    //public Highlighter Highlighter
    //{
    //    get => this.highlighter;
    //    set => this.highlighter = value;
    //}

    private void InitializeComponents()
    {
        if (container is not null)
        {
            // Initialize ErrorProvider if not set
            if (errorProvider == null)
            {
                errorProvider = new ErrorProvider();
            }

            // Initialize Highlighter if not set
            //if (highlighter == null)
            //{
            //    highlighter = new Highlighter();
            //    container.Add(highlighter);
            //}
        }
    }

    // ISupportInitialize implementation for design-time initialization
    public void BeginInit() { }

    public void EndInit()
    {
        InitializeComponents();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            errorProvider?.Dispose();
            //highlighter?.Dispose();
        }
        base.Dispose(disposing);
    }
}