namespace Ejercicio3IC3381027;

public partial class Notas : ContentPage
{
	public Notas()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
		string nombre = txtNombre.Text;
		double N1, N2, N3, N4,N5, promedio;	
		N1 = Convert.ToDouble(Nota1Entry.Text);
        N2 = Convert.ToDouble(Nota2Entry.Text);
		N3 = Convert.ToDouble(Nota3Entry.Text);
        N4 = Convert.ToDouble(Nota4Entry.Text);
        N5 = Convert.ToDouble(Nota5Entry.Text);
        promedio = (N1 + N2 + N3 + N4 + N5) / 5;

        lblPromedio.Text = $"El promedio de {nombre} es: {promedio}";
    }
}