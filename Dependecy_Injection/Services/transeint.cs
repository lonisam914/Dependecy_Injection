namespace Dependecy_Injection.Services
{
	public class transeint : Itransient
	{
		private readonly Guid Id;

		public transeint()
		{
			Id = Guid.NewGuid();
		}

		public string Guide()
		{
			return Id.ToString();
		}
	}
}
