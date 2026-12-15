namespace Analyzer

[<AutoOpen>]
module Types =

    type AnalysisResult =
        { CharCount: int
          CharNoSpaces: int
          LineCount: int
          WordCount: int
          UniqueWords: int
          SentenceCount: int
          ParagraphCount: int
          AvgWordLength: float
          AvgWordsPerSentence: float
          LongestWord: string
          ReadingMinutes: float
          TopWords: (string * int) list }