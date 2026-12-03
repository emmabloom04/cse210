class Word {

    string _word;

    public Word() {
        _word = "";
    }
    
    public Word(string word) {
        _word = word;
    }

    public string HideWord(string word) {
        int length = word.Length;
        string underscores = new string('_', length);
        
        return underscores;
    }

    public void Hide()
    {
        int length = _word.Length;
        _word = new string('_', length);
    }
    public void SetWord(string word)
    {
        _word = word;
    }
    public string GetWord()
    {
        return _word;
    }
    public void Display()
    {
        Console.WriteLine($"{_word}");
    }
}