using RepositoryManager.Services;

namespace UnitTest
{
    public class UnitTest1
    {
        private Repository _repo;
        private readonly string jsonString = "{\"Name\":\"Jane Doe\",\"Age\":30}";
        private readonly string xmlString = "<Person><Id>1</Id><Name>John</Name><Age>30</Age></Person>";

        public UnitTest1()
        {
            _repo = new Repository();
            _repo.Register("001", jsonString, 1);
            _repo.Register("003", xmlString, 2);
        }

        #region Test Register
        [Fact]
        public void TestRegisterNullItem()
        {
            // Both empty
            var nullEx = Assert.Throws<NullReferenceException>(() =>
                _repo.Register("", "", 0));

            // itemContent empty
            var nullEx1 = Assert.Throws<NullReferenceException>(() =>
                _repo.Register("1", "", 0));

            // itemName empty
            var nullEx2 = Assert.Throws<NullReferenceException>(() =>
                _repo.Register("", "json", 0));

            Assert.Equal("Item cannot be null or empty", nullEx.Message);
            Assert.Equal("Item cannot be null or empty", nullEx1.Message);
            Assert.Equal("Item cannot be null or empty", nullEx2.Message);
        }

        [Fact]
        public void TestRegisterMissType()
        {
            // Type 1 with wrong itemContent json format
            var jsonEx = Assert.Throws<Exception>(() =>
                _repo.Register("001", "{\"Name\":\"Jane Doe\",\"Age\":30", 1));

            // Type 1 with xml format itemContent
            var jsonEx1 = Assert.Throws<Exception>(() =>
                _repo.Register("001", "<Person><Id>1</Id><Name>John</Name><Age>30</Age></Person>", 1));

            // Type 2 with wrong itemContent xml format
            var xmlEx = Assert.Throws<Exception>(() =>
                _repo.Register("001", "<Person><Id>1</Id><Name>John</Name><Age>30</Age><Person>", 2));
            // Type 2 with json format itemContent
            var xmlEx1 = Assert.Throws<Exception>(() =>
                _repo.Register("001", "{\"Name\":\"Jane Doe\",\"Age\":30}", 2));

            var wrongTypeEx = Assert.Throws<Exception>(() =>
                _repo.Register("001", "<>", 0));

            Assert.Equal("Invalid json format", jsonEx.Message);
            Assert.Equal("Invalid json format", jsonEx1.Message);

            Assert.Equal("Invalid xml format", xmlEx.Message);
            Assert.Equal("Invalid xml format", xmlEx1.Message);

            Assert.Equal("Invalid itemType value", wrongTypeEx.Message);
        }

        [Fact]
        public void TestExistingItemName()
        {
            var existingItemEx = Assert.Throws<Exception>(() =>
                _repo.Register("001", "{\"Name\":\"Jane Doe\",\"Age\":30}", 1));

            Assert.Equal("Cannot add item with existing itemName", existingItemEx.Message);
        }

        [Fact]
        public void TestRegisterHappyFlow()
        {
            // Type 1 with correct itemContent json format and unique itemName
            var jsonEx = Record.Exception(() => _repo.Register("002", "{\"Name\":\"Jane Doe\",\"Age\":30}", 1));

            // Type 2 with correct itemContent xml format and unique itemName
            var xmlEx = Record.Exception(() => _repo.Register("004", "<Person><Id>1</Id><Name>John</Name><Age>30</Age></Person>", 2));

            Assert.Null(jsonEx);
            Assert.Null(xmlEx);
        }
        #endregion

        #region Test Retrieve
        [Fact]
        public void TestRetrieveNonExistItem()
        {
            var notFoundEx = Assert.Throws<FileNotFoundException>(() =>
                _repo.Retrieve("002"));

            Assert.Equal("Item doesn't exist", notFoundEx.Message);
        }

        [Fact]
        public void TestRetrieveHappyFlow()
        {
            var itemContent = _repo.Retrieve("001");

            Assert.Equal(itemContent, jsonString);
        }
        #endregion

        #region Test GetType
        [Fact]
        public void TestGetTypeNonExistItem()
        {
            var notFoundEx = Assert.Throws<FileNotFoundException>(() =>
                _repo.GetType("002"));

            Assert.Equal("Item doesn't exist", notFoundEx.Message);
        }

        [Fact]
        public void TestJsonHappyFlow()
        {
            var itemType = _repo.GetType("001");
            Assert.Equal(1, itemType);
        }

        [Fact]
        public void TestXMLHappyFlow()
        {
            var itemType = _repo.GetType("003");
            Assert.Equal(2, itemType);
        }
        #endregion

        #region Test Deregister
        [Fact]
        public void TestDeregisterNonExistItem()
        {
            var notFoundEx = Assert.Throws<FileNotFoundException>(() =>
                _repo.Deregister("002"));

            Assert.Equal("Item doesn't exist", notFoundEx.Message);
        }

        [Fact]
        public void TestDeregisterHappyFlow()
        {
            var deRegEx = Record.Exception(() =>
                _repo.Deregister("001"));

            Assert.Null(deRegEx);

            var check01 = Assert.Throws<FileNotFoundException>(() =>
                _repo.Retrieve("001"));

            Assert.Equal("Item doesn't exist", check01.Message);
        }
        #endregion
    }
}
