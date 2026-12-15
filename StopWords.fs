namespace Analyzer

[<AutoOpen>]
module StopWords =

    let stopWords : Set<string> =
        set [
      
            "a"; "an"; "the"; "and"; "or"; "but"; "if"; "of"; "to"; "in"; "on"; "at"; "by"; "for"
            "with"; "from"; "as"; "is"; "are"; "was"; "were"; "be"; "been"; "being"; "am"
            "it"; "its"; "this"; "that"; "these"; "those"; "i"; "you"; "he"; "she"; "we"; "they"
            "me"; "him"; "her"; "us"; "them"; "my"; "your"; "his"; "our"; "their"
            "not"; "no"; "so"; "do"; "does"; "did"; "have"; "has"; "had"; "will"; "would"
            "can"; "could"; "should"; "than"; "then"; "there"; "here"; "what"; "which"; "who"
            "when"; "where"; "how"; "all"; "any"; "some"; "into"; "about"; "up"; "out"
        ]   
