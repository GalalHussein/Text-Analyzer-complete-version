namespace Analyzer

open System
open System.Text.RegularExpressions

[<AutoOpen>]
module Tokenizer =

    let private wordRegex =
        Regex(@"[\p{L}\p{N}]+(?:['’\-][\p{L}\p{N}]+)*", RegexOptions.Compiled)

    let tokenize (text: string) : string list =
        wordRegex.Matches(text)
        |> Seq.cast<Match>
        |> Seq.map (fun m -> m.Value.ToLowerInvariant())
        |> List.ofSeq

    let countSentences (text: string) : int =
        if String.IsNullOrWhiteSpace text then
            0
        else
            Regex.Split(text, @"[.!?؟]+(?:\s+|$)")
            |> Array.filter (fun s -> not (String.IsNullOrWhiteSpace s))
            |> Array.length

    let countParagraphs (text: string) : int =
        if String.IsNullOrWhiteSpace text then
            0
        else
            Regex.Split(text, @"(?:\r?\n\s*){2,}")
            |> Array.filter (fun s -> not (String.IsNullOrWhiteSpace s))
            |> Array.length

    let countLines (text: string) : int =
        if String.IsNullOrEmpty text then 0 else text.Split('\n').Length
