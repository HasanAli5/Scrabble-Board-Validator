using Newtonsoft.Json;
public static class ScrambleBoardChecker
{

    static List<string> wordsarray = new();

    static void Setup()
    {
        JsonTextReader words = new(new StreamReader(@".\words_dictionary.json"));
        while (words.Read())
        {
            if ((words.Value != null) && (words.Value.ToString() != "1"))
            {
                wordsarray.Add(words.Value.ToString());
            }
        }
    }

    public static string CheckBoard(string[,] board)
    {
        if (wordsarray.Count == 0)
        {
            Setup();
        }
        string preword = string.Empty;
        for (int j = 0; j < board.GetLength(1); j++)//doing horizontal scan
        {
            for (int i = 0; i < board.GetLength(0); i++)
            {
                if (board[i, j] != null)//read to add a letters to word
                {
                    preword += board[i, j].ToString();
                }
                if (board[i, j] != null && (board.GetLength(0) == i + 1 || board[i + 1, j] == null) && preword.Length > 0)//is ending of word
                {
                    if (preword.Length == 1)//if letter in iso
                    {
                        bool vertadj = false;
                        if (j != 0)//check up
                        {
                            if (board[i, j - 1] != null)
                            {
                                vertadj = true;
                            }
                        }
                        if (j + 1 != board.GetLength(1))//check down
                        {
                            if (board[i, j + 1] != null)
                            {
                                vertadj = true;
                            }
                        }
                        if (vertadj != true)
                        {
                            return false.ToString() + $": error @({i},{j}) {preword} is not word";
                        }
                    }
                    else//iterate through dictionary to see if is a word
                    {
                        bool isword = false;
                        for (int k = 0; k < wordsarray.Count; k++)
                        {
                            if (wordsarray[k] == preword)
                            {
                                isword = true;
                            }
                        }
                        if (isword != true)
                        {
                            return false.ToString() + $": error @({i},{j}) {preword} is not word";
                        }
                    }
                    preword = string.Empty;
                }
            }
        }
        preword = string.Empty;
        for (int i = 0; i < board.GetLength(0); i++)//vertical
        {
            for (int j = 0; j < board.GetLength(1); j++)
            {
                if (board[i, j] != null)//read to add a letters to word
                {
                    preword += board[i, j].ToString();
                }
                if (board[i, j] != null && (j + 1 == board.GetLength(1) || board[i, j + 1] == null) && preword.Length > 0)//ending of word
                {
                    if (preword.Length == 1)//if letter in iso
                    {
                        bool vertadj = false;
                        if (i != 0)//check left
                        {
                            if (board[i - 1, j] != null)
                            {
                                vertadj = true;
                            }
                        }
                        if (i + 1 != board.GetLength(0))//check right
                        {
                            if (board[i + 1, j] != null)
                            {
                                vertadj = true;
                            }
                        }
                        if (vertadj != true)
                        {
                            return false.ToString() + $": error @({i},{j}) {preword} is not word";
                        }
                    }
                    else//iterate through dictionary to see if is a word
                    {
                        bool isword = false;
                        for (int k = 0; k < wordsarray.Count; k++)
                        {
                            if (wordsarray[k] == preword)
                            {
                                isword = true;
                            }
                            else if (wordsarray[k].Reverse() == preword)
                            {
                                isword = true;
                            }
                        }
                        if (isword != true)
                        {
                            return false.ToString()+$": error @({i},{j}) {preword} is not word";
                        }
                    }

                    preword = string.Empty;
                }

            }
        }
        return true.ToString();
    }
}
