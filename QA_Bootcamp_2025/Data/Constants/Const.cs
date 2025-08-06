namespace QA_Bootcamp_2025.Data.Constants
{
    public static class Const
    {
        public const int SmallTime = 5;
        public const int NormalTime = 10;
        public const int MediumTime = 30;
        public const int LongTime = 60;
        public const float ImportantRenderizingWaitTime = 1.5f;
        public static int ToMiliseconds(this object seconds)
        {
            return Convert.ToInt32(Convert.ToDouble(seconds) * 1000);
        }
    }
}