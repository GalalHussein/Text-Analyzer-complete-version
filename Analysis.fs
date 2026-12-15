namespace Analyzer

open System

[<AutoOpen>]
module Analysis =

    let analyze (text: string) (topN: int) (ignoreStop: bool) : AnalysisResult =
        let words = tokenize text
        let wc = List.length words
        let sentences = countSentences text

        let counted =
            if ignoreStop then
                words |> List.filter (fun w -> w.Length > 1 && not (stopWords.Contains w))
            else
                words

        let top =
            counted
            |> List.countBy id
            |> List.sortBy (fun (w, c) -> (-c, w))
            |> List.truncate topN

        let totalLetters = words |> List.sumBy String.length

        { CharCount = text.Length
          CharNoSpaces = text |> Seq.filter (fun c -> not (Char.IsWhiteSpace c)) |> Seq.length
          LineCount = countLines text
          WordCount = wc
          UniqueWords = words |> List.distinct |> List.length
          SentenceCount = sentences
          ParagraphCount = countParagraphs text
          AvgWordLength = if wc = 0 then 0.0 else float totalLetters / float wc
          AvgWordsPerSentence = if sentences = 0 then 0.0 else float wc / float sentences
          LongestWord =
            match words with
            | [] -> ""
            | l -> l |> List.maxBy (fun (w: string) -> w.Length)
          ReadingMinutes = float wc / 200.0
          TopWords = top }
