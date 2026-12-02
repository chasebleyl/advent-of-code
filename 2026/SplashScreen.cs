using System;

namespace AdventOfCode.Y2026;

class SplashScreenImpl : SplashScreen {

    public void Show() {

        var color = Console.ForegroundColor;
        Write(0xcc00, false, "           ▄█▄ ▄▄█ ▄ ▄ ▄▄▄ ▄▄ ▄█▄  ▄▄▄ ▄█  ▄▄ ▄▄▄ ▄▄█ ▄▄▄\n           █▄█ █ █ █ █ █▄█ █ █ █   █ █ █▄ ");
            Write(0xcc00, false, " █  █ █ █ █ █▄█\n           █ █ █▄█ ▀▄▀ █▄▄ █ █ █▄  █▄█ █   █▄ █▄█ █▄█ █▄▄  {'year': 2026}\n          ");
            Write(0xcc00, false, "  \n           ");
            Write(0x666666, false, "  -    _||    -   __       - ///////  ///////// #       \n                 /__\\       /__\\   -   ////");
            Write(0x666666, false, "///  ///////// #@  ");
            Write(0xcccccc, false, " 1 ");
            Write(0x666666, false, "**\n           ");
            Write(0x333333, false, ".--_T |_n|  /\\   |_n|      ///////  ///////// ###       \n           'o-OO\\IIIII/__\\IIIIIIIIIIIIIIIII");
            Write(0x333333, false, "IIIIIIIIIIIIII/##\n           ");
            Write(0x666666, false, "||_     *  |n_|      -     ////////// ____ ###H##       \n           /__\\    |         -    -  //////");
            Write(0x666666, false, "//// /|XX|\\ ##H##  ");
            Write(0xcccccc, false, " 2 ");
            Write(0x666666, false, "**\n           ");
            Write(0x333333, false, "|_n|     /\\              //////////  |_[]_| #@H@#       \n                   /__\\                    ");
            Write(0x333333, false, "  ###@####@###H##\n                   |__|                     IIIIIIIIIIIII\\##       \n              ");
            Write(0x333333, false, "                              #######@###@###@  ");
            Write(0x666666, false, " 3\n           ");
            Write(0x333333, false, "                                   #@#####              \n                                           ");
            Write(0x333333, false, "                 \n                                                                   \n              ");
            Write(0x333333, false, "                                              \n                                                     ");
            Write(0x333333, false, "              \n                                                            \n                        ");
            Write(0x333333, false, "                                           \n                                                        ");
            Write(0x333333, false, "    \n                                                                   \n                           ");
            Write(0x333333, false, "                                 \n                                                                  ");
            Write(0x333333, false, " \n                                                            \n                                     ");
            Write(0x333333, false, "                              \n                                                            \n        ");
            Write(0x333333, false, "   \n");
            
        Console.ForegroundColor = color;
        Console.WriteLine();
    }

    private static void Write(int rgb, bool bold, string text){
       Console.Write($"\u001b[38;2;{(rgb>>16)&255};{(rgb>>8)&255};{rgb&255}{(bold ? ";1" : "")}m{text}");
    }
}