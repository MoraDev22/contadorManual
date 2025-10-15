namespace ContadorManual.GUI.Models;

public class Contador
{
    //Variable de instancia
    private int _contador;

    //Método get y set de la variable de instancia _conteo
    public int Conteo
    {
        get => this._contador;

        set
        {
            if (this._contador != value)
            {
                this._contador = value;
            }
        }
    }

    //Método constructor
    public Contador()
    {
        Conteo = 0;
    }

    //Método encargado de incrementar en uno la variable de instancia
    public void Contar() => Conteo++;

    //Método encargado de inicializar la variable de instancia en 0
    public void Reiniciar() => Conteo = 0;

}
