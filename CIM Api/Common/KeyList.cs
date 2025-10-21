namespace CIM_Api.Common
{
    public class KeyList
    {
        private string[] SecurityKeys = new string[15] { "abxfmvfASkb7+CKKqLPoeg==", "G19RhwJWg15ArOvo7Qqbtw==", "PjX5gXcCIAI4rG/xkNqGvg==", "R0F/GLuiOERhFwnOyU3+1w==", "ToiH2eCcbG3xbLqG0khgMg==",
                "xPIoj9f5AOfIOltsyL78OA==", "EOpvH7xaZDMEw3zG4yo3/w==", "0WOM+fRhPz0aNRmLaq/qbw==", "V506/wIKIbj9mOQeb6jmjw==", "B5UgPS2TAaqk3C/PpikKAA==",
                "gVZbBma/t8n2lXjIo9qpcQ==", "tku2SmtXTuqECfrrB6KD1w==", "gKzJwwvKP/ZFa1y1JoEUKg==", "dlo9HdWJBy9M50diNOxOqA==", "34kFS8iE1VU7/wQHqLuI0w==" };
        public string key()
        {

            Random rand = new Random();
            int index = rand.Next(SecurityKeys.Length);
            string _key = SecurityKeys[index];
            return _key;
        }
        public bool MatchAccessKey(string key)
        {
            bool isExist = false;
            isExist = SecurityKeys.Contains(key);
            return isExist;
        }
    }
}
