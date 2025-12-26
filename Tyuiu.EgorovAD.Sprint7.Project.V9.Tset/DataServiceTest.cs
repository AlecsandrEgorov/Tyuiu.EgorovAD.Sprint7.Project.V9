namespace Tyuiu.EgorovAD.Sprint7.Project.V9.Tset
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string outputFile = @"C:\мусор\DataSet.csv";
            FileInfo file = new FileInfo(outputFile);

            bool filesInf = file.Exists;

            bool wait = true;

            Assert.AreEqual(wait, filesInf);
        }
    }
}
