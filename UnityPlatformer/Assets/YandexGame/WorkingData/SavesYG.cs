namespace YG
{
    [System.Serializable]
    public class SavesYG
    {
        // "Технические сохранения" для работы плагина (Не удалять)
        public int idSave;
        public bool isFirstSession = true;
        public string language = "ru";
        public bool promptDone;


        public Level[] levels = { 
            new Level(0, true), 
            new Level(0, false),
            new Level(0, false),
            new Level(0, false)
                ,
            new Level(0, false)
                ,
            new Level(0, false)
                ,
            new Level(0, false)
                ,
            new Level(0, false)
                ,
            new Level(0, false)
                ,
            new Level(0, false)
                ,
            new Level(0, false)
                ,
            new Level(0, false)
                ,
            new Level(0, false)
                ,
            new Level(0, false)
                ,
            new Level(0, false)
        };
        public bool isTurnedSound = true;

        public SavesYG()
        {
        }
    }
}
