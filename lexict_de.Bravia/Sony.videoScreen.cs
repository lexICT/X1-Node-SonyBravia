namespace lexict_de.Bravia
{
    public partial class BraviaControl
    {
        public bool SetSceneSetting(object sceneSetting)
        {
            var response = PostRequest($"videoScreen", new
            {
                method = "setSceneSetting",
                version = "1.0",
                id = _id++,
                @params = new[] { new { sceneSetting } }
            });
            return true;
        }
    }
}