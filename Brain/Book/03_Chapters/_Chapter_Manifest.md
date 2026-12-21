# Chapter Manifest

One chapter file path per line, in the order they should be reviewed. The Book Reviewer (TARS) reads this file first, then requests each chapter one at a time, top to bottom.

**Paths here must be full absolute paths (e.g. `C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_01_The_Spark.md`), not root-relative ones.** This is a workaround for a real bug: when TARS echoes a requested path back in a `[REQUEST_FILE]` line, the engine checks `File.Exists()` on that exact path with no resolution against the LP root   a root-relative path silently fails that check (no warning logged) and the turn just stalls with no reply ever sent. An absolute path always resolves correctly regardless of the app's working directory. See `Fix_Backlog.md` for the full writeup.

To add a chapter to the pipeline, add its full absolute path as a new line below   no code or job-sheet changes are needed.

C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_01_The_Spark.md
C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_02_The_Machine_Answers_Back.md
C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_03_The_Path_Becomes_Clear.md
C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_04_The_First_Systems_Builder.md
C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_05_Entrepreneurship.md
C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_06_Platforms_and_Communication.md
C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_07_Enterprise_Architecture.md
C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_08_The_Next_Question.md
C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_09_Scaling_Reality.md
C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_10_Building_Beyond_Software.md
C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_11_The_System_Enabler.md
C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_12_AI_Collaboration.md
C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_13_TruthEngine.md
C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_14_Energy_Simulator.md
C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_15_The_Learning_Continues.md
