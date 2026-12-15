using System;

class Program {

  public static int Minhafuncao(){
    return 4;
  }

  public static void Minhafuncao2(){
    Console.WriteLine("farwell");
  }
  
  public static void Main (string[] args) {
    string[] carros = {"Volvo", "BMW", "Ford", "Mazda"};
    int[,] DadosCarros = {
                          {2007, 4, 102000}, 
                          {2012, 8, 20200}, 
                          {2015, 3, 32000}, 
                          {2017, 6, 42000}
      };/* ano, final daa placae quilometragem*/
    Console.WriteLine(DadosCarros[1,0]);
    Console.WriteLine(DadosCarros[1,1]);

    Console.WriteLine(Minhafuncao());
    Minhafuncao2();
    
    }
}