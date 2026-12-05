using System;

namespace AdventOfCode.Y2026;

class SplashScreenImpl : SplashScreen {

    public void Show() {

        var color = Console.ForegroundColor;
        Write(0xcc00, false, "           ▄█▄ ▄▄█ ▄ ▄ ▄▄▄ ▄▄ ▄█▄  ▄▄▄ ▄█  ▄▄ ▄▄▄ ▄▄█ ▄▄▄\n           █▄█ █ █ █ █ █▄█ █ █ █   █ █ █▄ ");
            Write(0xcc00, false, " █  █ █ █ █ █▄█\n           █ █ █▄█ ▀▄▀ █▄▄ █ █ █▄  █▄█ █   █▄ █▄█ █▄█ █▄▄  {:year 2026}\n            ");
            Write(0xcc00, false, "\n           ");
            Write(0x666666, false, "  -    ");
            Write(0xff0000, false, "_");
            Write(0xaaaaaa, false, "||");
            Write(0x666666, false, "    -   __       - ///////  ///////// #       \n                 ");
            Write(0xff0000, false, "/__\\");
            Write(0x666666, false, "       /__\\   -   ///////  ///////// #@  ");
            Write(0xcccccc, false, " 1 ");
            Write(0xffff66, false, "**\n                 ");
            Write(0xff0000, false, "|_");
            Write(0x9b715b, false, "n");
            Write(0xff0000, false, "|  /\\");
            Write(0x333333, false, "   |_n|      ///////  ///////// ###       \n           IIIIIIIIIII");
            Write(0xff0000, false, "/__\\");
            Write(0x333333, false, "IIIIIIIIIIIIIIIIIIIIIIIIIIIIIII/##\n           ");
            Write(0xaaaaaa, false, "||");
            Write(0x9900, false, "_     ");
            Write(0xffff66, true, "*  ");
            Write(0xff0000, false, "|");
            Write(0x9b715b, false, "n");
            Write(0xff0000, false, "_|");
            Write(0x666666, false, "      -     ////////// ____ ###H##       \n           ");
            Write(0x9900, false, "/__\\    ");
            Write(0xff0000, false, "|");
            Write(0x666666, false, "         -    -  ////////// /|XX|\\ ##H##  ");
            Write(0xcccccc, false, " 2 ");
            Write(0x666666, false, "**\n           ");
            Write(0x9900, false, "|_");
            Write(0x9b715b, false, "n");
            Write(0x9900, false, "|     /\\");
            Write(0x333333, false, "              //////////  |_[]_| #@H@#       \n                   ");
            Write(0x9900, false, "/__\\");
            Write(0x333333, false, "              -       ###@####@###H##\n                   ");
            Write(0x9900, false, "|__|");
            Write(0x666666, false, "                - \\IIIIIIIIIIIIIII\\##       \n                                   - []  H  #######@###");
            Write(0x666666, false, "@###@  ");
            Write(0xcccccc, false, " 3 ");
            Write(0x666666, false, "**\n           ");
            Write(0x333333, false, "                       - [][] H [] #@#####  ..  .       \n                                   []    H ");
            Write(0x333333, false, " .''''''...'  '' \n           ");
            Write(0x666666, false, "                       [][]   H  ====  ~    ~   ~       \n                                      [] H ");
            Write(0x666666, false, ".' ~     ~    ~    ");
            Write(0xcccccc, false, " 4 ");
            Write(0x666666, false, "**\n           ");
            Write(0x333333, false, "                              H '..... ~ .''.  .'       \n                                         /I");
            Write(0x333333, false, "IIII/ '''    ''  \n                                      |\\|\\|\\|| H                   \n              ");
            Write(0x333333, false, "                     -  |_____n|                ");
            Write(0x666666, false, " 5\n           ");
            Write(0x333333, false, "                              -                         \n                                      -    ");
            Write(0x333333, false, " -               \n                                                                   \n              ");
            Write(0x333333, false, "                                              \n                                                     ");
            Write(0x333333, false, "              \n                                                            \n           \n");
            
        Console.ForegroundColor = color;
        Console.WriteLine();
    }

    private static void Write(int rgb, bool bold, string text){
       Console.Write($"\u001b[38;2;{(rgb>>16)&255};{(rgb>>8)&255};{rgb&255}{(bold ? ";1" : "")}m{text}");
    }
}