namespace Dependecy_Injection.Services
{
	public class Scopped : Iscoppeed
	{
		private readonly Guid Id;

		public Scopped()
		{
			Id = Guid.NewGuid();
		}

		public string Guide()
		{
			return Id.ToString();
		}
	}
}
