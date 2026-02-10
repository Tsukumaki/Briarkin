using RimWorld;
using Verse.AI;

namespace Briarkin
{
	public class MentalState_DistractedWander : MentalState
	{
		public override bool AllowRestingInBed => false;
		public override RandomSocialMode SocialModeMax()
		{
			return RandomSocialMode.Off;
		}
	}
}
