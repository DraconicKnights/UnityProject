
namespace Utils
{
    public class GameUtils
    {
        public void SaveData<T>(T data, string filePath)
        {
            JsonController.WriteToJson(data, filePath);
        }

        public T LoadData<T>(string filePath)
        {
            return JsonController.LoadFromJson<T>(filePath);
        }

        public bool CheckFileExists(string filePath)
        {
            return JsonController.CheckFileExists(filePath);
        }
    }
}