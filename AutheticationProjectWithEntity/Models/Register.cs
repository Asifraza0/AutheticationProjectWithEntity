namespace AutheticationProjectWithEntity.Models
{
    public class Register : IRegister
    {
        public string AuthDb { get; }

        public Register(string connectionString)
        {
            AuthDb = connectionString;
        }
    }
}
