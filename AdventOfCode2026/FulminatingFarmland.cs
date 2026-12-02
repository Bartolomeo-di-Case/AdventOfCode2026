namespace AdventOfCode2026;

public static class FulminatingFarmland
{
    private const string EXAMPLE_INPUT = "roygbvroygbvroygbv";

    private const string MY_INPUT =
        "yyyyrooroogoyorgvgggvryrrrgoggrrgrrgvrgryrgyryvgyoyyvvooggoryyvvgggvyyyyyrgvroyorrrggrrryrggrygrrorgrggrgrvgrvyvogyrrvvoyrorgyrryrooroogyvrvogvrvryvyvroroorggoyoyoygrvyvrvgyggoggrgyoggyooyryvvygyovorrryvyygyvggrggrrgyggvvrrrgrgyyrogyvovgrrrrggrggoyyrgryrrgrrryyygvrgvvovovyyovrgyoyrrvrgrvrrrrrrorgyrvvrggryrryvgvrgyrvgrvoyovyvgrorrygrrvrovgyrvorovvggyrgovyryvryyyyrrgovrygovvgorvgoryrrygooygvgyrgyvgryyovrryyrvooogrrgygogyrvyvrrgrvrgvrrgrgryyyyroyrvvvorggovyyyrorrvgygggrvryyyoyrggrrrvrgvroyggrrgvororyryooroygyroovyyrvyvyyrrgvvggoyrooyogoyyoyrryrorrrgrgvgvgyogvgorvrvyrgooyyoyyrgyyygrvryrrvgvrrggyvrrvrvgoyyyvgoyvoyryyovrryyyovvvygoggvoygyoovoyoyyovrgrrvrgggrygggvyvvygvgrgvgroygyoyyrrorrroroyoygvvgrrgoyyryvvgyvrovgrogyvryrovovvyorgygvyrvvgryygyygoygryroryyrgovyvvvgroggrygyryyyyygygyyvyorgryyrvggrorgyvoggyrgrrrggyovgvvgyyyyogyroygygvryyrygyrovrryooovygvgryrgrroyyrggvggrgrgvgryroyvgoyvrgyroyygyggrryygrorygrgyorvgoogyyvgggrvrrrrrvvygvryyrryggryogyyrygygyvoyvvvvoggoggryryyrvyrygrorrryyrrrogggyyogyrgvyyryyvryryrryyvgrgvvovorrrgyrgygrvygryyrorvgoryrovyrgryrooorrygvgyggr";

    private static readonly List<char> m_values = ['r', 'o', 'y', 'g', 'b', 'v'];

    public static string PartOne()
    {
        int result = 0;
        char current = 'r';
        foreach (char c in MY_INPUT)
        {
            int traveled = MathMod(GetValue(c) - GetValue(current), 6);
            result += traveled;
            current = c;
        }

        return result.ToString();
    }
    
    public static string PartTwo()
    {
        IOrderedEnumerable<char> sorted = MY_INPUT.OrderByDescending(c => c, new Comparer());

        char previousChar = 'r';
        int result = 0;
        foreach (char c in sorted)
        {
            if (c != previousChar)
            {
                result += MathMod(GetValue(c) - GetValue(previousChar), 6);
            }
            else
            {
                result += 6;
            }
            
            previousChar = c;
        }

        return result.ToString();
    }

    private static int MathMod(int a, int b)
    {
        return a == 0 ? b : (a % b + b) % b;
    }

    private static int GetValue(char c)
    {
        return m_values.IndexOf(c) + 1;
    }

    private class Comparer : IComparer<char>
    {
        public int Compare(char x, char y)
        {
            return MathMod(m_values.IndexOf(x), 6).CompareTo(MathMod(m_values.IndexOf(y), 6));
        }
    }
}