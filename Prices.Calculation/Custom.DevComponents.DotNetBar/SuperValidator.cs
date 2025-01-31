using System.ComponentModel;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Validator;

namespace Prices.Calculation.Custom.DevComponents.DotNetBar;

[ToolboxBitmap(typeof(SuperTooltip), "Validator.SuperValidator.ico")]
[ToolboxItem(true)]
public partial class SuperValidator : Component
{
    private ErrorProvider errorProvider;
    private Highlighter highlighter;
    private eHighlightColor highlightColor;

    [Description("Indicates the error provider that is used by the validator to report validation errors.")]
    [Category("Behavior")]
    [DefaultValue(null)]
    public ErrorProvider ErrorProvider
    {
        get => this.errorProvider;
        set => this.errorProvider = value;
    }

    [Description("Highlighter component that is used to highlight validation errors.")]
    [Category("Appearance")]
    [DefaultValue(null)]
    public Highlighter Highlighter
    {
        get => this.highlighter;
        set => this.highlighter = value;
    }

    [Category("Appearance")]
    [DefaultValue(eHighlightColor.Red)]
    public eHighlightColor HighlightColor
    {
        get => this.highlightColor;
        set => this.highlightColor = value;
    }


    // Detect when the component is added to a form in the designer
    public override ISite Site
    {
        set
        {
            base.Site = value;
            if (value != null && value.Container != null)
            {
                AssignErrorProvider(value.Container);
                AssignHighlighter(value.Container);
            }
        }
    }

    private void AssignErrorProvider(IContainer container)
    {
        // Try to find an existing ErrorProvider in the container
        foreach (IComponent component in container.Components)
        {
            if (component is not ErrorProvider existingErrorProvider) continue;
            this.errorProvider = existingErrorProvider;
            return;
        }

        // If no ErrorProvider was found, create a new one
        var newErrorProvider = new ErrorProvider();
        container.Add(newErrorProvider);
        this.errorProvider = newErrorProvider;
    }

    private void AssignHighlighter(IContainer container)
    {
        // Try to find an existing ErrorProvider in the container
        foreach (IComponent component in container.Components)
        {
            if (component is not Highlighter existingHighlighter) continue;
            this.highlighter = existingHighlighter;
            return;
        }

        // If no ErrorProvider was found, create a new one
        var newHighlighter = new Highlighter();
        container.Add(newHighlighter);
        this.highlighter = newHighlighter;
    }
}

//public class SuperValidator2 : Component, ISupportInitialize
//{
//    private ErrorProvider errorProvider;
//    private Highlighter highlighter;
//    private IContainer container;

//    public SuperValidator2(IContainer container)
//    {
//        container?.Add(this);
//        this.container = container;
//        InitializeComponents();
//    }

//    [Description("Indicates the ErrorProvider that is used by the validator to report validation errors.")]
//    [Category("Behavior")]
//    public ErrorProvider ErrorProvider
//    {
//        get => this.errorProvider;
//        set => this.errorProvider = value;
//    }

//    [Description("Highlighter component that is used to highlight validation errors.")]
//    [Category("Appearance")]
//    [DefaultValue(null)]
//    public Highlighter Highlighter
//    {
//        get => this.highlighter;
//        set => this.highlighter = value;
//    }

//    private void InitializeComponents()
//    {
//        if (container != null)
//        {
//            // Initialize ErrorProvider if not set
//            if (errorProvider == null)
//            {
//                errorProvider = new ErrorProvider(container);
//            }

//            // Initialize Highlighter if not set
//            if (highlighter == null)
//            {
//                highlighter = new Highlighter(); 
//                container.Add(highlighter);
//            }
//        }
//    }

//    // ISupportInitialize implementation for design-time initialization
//    public void BeginInit() { }

//    public void EndInit()
//    {
//        InitializeComponents();
//    }

//    protected override void Dispose(bool disposing)
//    {
//        if (disposing)
//        {
//            errorProvider?.Dispose();
//            highlighter?.Dispose();
//        }
//        base.Dispose(disposing);
//    }
//}