using System;
//The sun must be uniq
class Soleil{
    private int temperature = 15000000;
    private static Soleil sun;
    private Soleil() {
        Console.WriteLine("Le soleil existe");
    }
    public static Soleil creationSoleil() {
        if(sun == null) {
            sun = new Soleil();
        }
        return sun; 
    }
    public void seLever(){
        Console.WriteLine("Je me leve");
    } 
    public void seCoucher() {
        Console.WriteLine("Je me couche");
    }
    public int getTemp(){
        return temperature;
    }
    public void setTemp(int temp) {
        temperature = temp;
    }
}
