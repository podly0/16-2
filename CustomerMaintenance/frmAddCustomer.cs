using Murach.Validator;

namespace CustomerMaintenance;

public partial class frmAddCustomer : Form
{
    /// <summary>
    /// Initializes a new instance of the <see cref="frmAddCustomer"/> class.
    /// </summary>
    public frmAddCustomer()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Represents a customer associated with the current context.
    /// </summary>
    /// <remarks>This field is initialized to a non-null value before use. It is intended for internal use
    /// only.</remarks>
    private Customer customer = null!;

    /// <summary>
    /// Displays a dialog to create a new customer and returns the created customer.
    /// </summary>
    /// <returns>A <see cref="Customer"/> object representing the newly created customer.</returns>
    public Customer GetNewCustomer()
    {
        this.ShowDialog();
        return customer;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (IsValidData())
        {
            customer = new Customer(txtFirstName.Text, txtLastName.Text, txtEmail.Text);
            this.Close();
        }
    }

    /// <summary>
    /// Validates the presence and format of customer data fields.
    /// </summary>
    /// <remarks>This method checks if the first name, last name, and email fields are present and if the
    /// email is in a valid format. If any validation fails, an error message is displayed in a message box.</remarks>
    /// <returns><see langword="true"/> if all fields are valid; otherwise, <see langword="false"/>.</returns>
    private bool IsValidData()
    {
        bool success = true;
        string errorMessage = "";

        errorMessage += Validator.IsPresent(txtFirstName.Text, nameof(Customer.FirstName));
        errorMessage += Validator.IsPresent(txtLastName.Text, nameof(Customer.LastName));
        errorMessage += Validator.IsValidEmail(txtEmail.Text, nameof(Customer.Email));

        if (errorMessage != "")
        {
            success = false;
            MessageBox.Show(errorMessage, "Entry Error");
        }
        return success;
    }

    /// <summary>
    /// Handles the Click event of the Cancel button, closing the current form.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Cancel button.</param>
    /// <param name="e">The event data associated with the Click event.</param>
    private void btnCancel_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}