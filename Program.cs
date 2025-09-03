class Sample
{
    static void Main()
    {
        var nums = new int[] { 1, 2, 9, 29, 35 };
        //30未満を抽出(メソッド構文)
        var numsMethod = nums.Where(x => x < 30);
    }
}