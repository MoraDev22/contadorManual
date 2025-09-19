using Microsoft.Maui.Platform;

namespace ContadorManual.GUI;

public partial class MainPage : ContentPage
{
    private int _conteo;
    public MainPage()
    {
        InitializeComponent();
        //_conteo lleva el control de la app
        _conteo = 0;
        ConteoLabel.Text = _conteo.ToString(); //Sincronizamos
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        this._conteo++;
        ConteoLabel.Text = _conteo.ToString(); //Sincronizamos
    }

    private void Button_Clicked_2(object sender, EventArgs e)
    {
        this._conteo = 0;
        ConteoLabel.Text = _conteo.ToString(); //Sincronizamos
    }

    // private void ActualizarVista()
    // {
    //     ConteoLabel.Text = _conteo.ToString();
    // }

}

