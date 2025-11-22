namespace Dependecy_Injection.Services
{
	public class singleton : Isingleton
	{
		private readonly Guid Id;

		public singleton()
		{
			Id = Guid.NewGuid();
		}

		public string Guide()
		{
			return Id.ToString();
		}

	}
}
