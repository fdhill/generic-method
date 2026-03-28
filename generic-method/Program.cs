namespace generic_method
{
    public class MyClass
    {
        public static void Main(string[] args)
        {
            HalloGeneric hg = new HalloGeneric();
            hg.SapaUser("kpl");

            DataGeneric<String> dg = new DataGeneric<String>("103082400012");
            dg.printData();
        }
    }
}
