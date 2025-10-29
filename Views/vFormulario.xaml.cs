namespace DhurtadoTaller1.Views;

public partial class vFormulario : ContentPage
{
	public vFormulario()
	{
		InitializeComponent();
	}

    private  void btnEnviar_Clicked(object sender, EventArgs e)
    {
        if (txtCorreo.Text != txtCcorreo.Text)
        {
            DisplayAlert("Error", "Los correos no coinciden.", "OK");
            return;
        }
        else
        {
            DisplayAlert("Inscripción Enviada", "Su inscripción fue enviada correctamente.", "Aceptar");
        }      
    }
}


    
