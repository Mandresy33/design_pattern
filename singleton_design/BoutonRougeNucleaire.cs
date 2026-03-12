//Il ne doit y avoir qu'un seul bouton pour activer la bombe
class BoutonRougeNucleaire {
    private static BoutonRougeNucleaire btn;
    private BoutonRougeNucleaire(){}
    public static BoutonRougeNucleaire Instance(){
        if(btn == null){
            btn = new BoutonRougeNucleaire();
        }
        return btn;
    }
    public void Appuyer() {
        Console.WriteLine("BOUUUMMM!!");
    }
}