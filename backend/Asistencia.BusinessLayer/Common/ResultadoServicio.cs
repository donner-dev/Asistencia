namespace Asistencia_BusinessLayer.Common;

public class ResultadoServicio<T> {
  public TipoResultado Tipo { get; set; }
  public string Mensaje { get; set; } = "";
  public T? Dato { get; set; }

  public static ResultadoServicio<T> Correcto(T dato) {
    ResultadoServicio<T> resultado = new ResultadoServicio<T>();
    resultado.Tipo = TipoResultado.Ok;
    resultado.Dato = dato;
    return resultado;
  }

  public static ResultadoServicio<T> Fallido(TipoResultado tipo, string mensaje) {
    ResultadoServicio<T> resultado = new ResultadoServicio<T>();
    resultado.Tipo = tipo;
    resultado.Mensaje = mensaje;
    return resultado;
  }
}