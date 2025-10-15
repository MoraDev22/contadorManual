using Microsoft.Maui.Platform;
using ContadorManual.GUI.Models;
namespace ContadorManual.GUI;

public partial class MainPage : ContentPage
{
    private Contador _conteo;
    public MainPage()
    {
        InitializeComponent();
        //_conteo lleva el control de la aplicación
        _conteo = new Contador();
        ActualizarVista(); //Sincronizamos
    }

    private void OnAumentarConteo(object sender, EventArgs e)
    {
        this._conteo.Conteo++;
        ActualizarVista(); //Sincronizamos
    }

    private void OnReiniciarConteo(object sender, EventArgs e)
    {
        this._conteo.Conteo = 0;
        ActualizarVista(); //Sincronizamos
    }

    //Método encargado de actualizar la interfaz de usuario
    private void ActualizarVista()
    {
        ConteoLabel.Text = _conteo.Conteo.ToString();
    }

}

