using System;
class Program
{
    static void Main()
    {
        ulong res = _(3, 4, 5, 10, 4, 7, 6, 6, 3);
        Console.WriteLine(res);
    }

    static ulong _(ulong x, ulong y, ulong l, ulong c1, ulong c2, ulong c3, ulong c4, ulong c5, ulong c6)
    {
        ulong perimetr = 2 * (x + y);
        ulong max_wall = (x > y) ? x : y;
        ulong black = l;
        ulong blue = 0;
        ulong rebuild_old_wall_price = 0;
        ulong lightblue = 0;
        ulong build_new_walls_price = 0;
        ulong red = 0;
        ulong destroy_and_stroy_walls_with_old_materal = 0;
        ulong res = 0;

        if (black < max_wall)
        {
            blue = black;
            rebuild_old_wall_price = blue * c1;
            lightblue = perimetr - blue;
            build_new_walls_price = lightblue * (c4 + c5);
            res = rebuild_old_wall_price + build_new_walls_price;
            return res;
        }
        
        blue = max_wall;
        rebuild_old_wall_price = blue * c1;
        red = black - blue;
        destroy_and_stroy_walls_with_old_materal = red * (c2 + c3);
        
    }

    //     ulong summary_p = 2 * (x + y);
    //     ulong min_wall = (x < y) ? x : y;
    //     ulong blue;
    //     ulong lightblue;
    //     ulong summary_price;
    //     ulong other;
    //     ulong extra_wall;
    //     ulong extra_wall_price;
    //     ulong tmp_need;
    //     ulong red;
    //     ulong extra_wall_2;
    //     ulong extra_wall_2_price;

    //     if (l < min_wall)
    //     {
    //         blue = l * c1;
    //         other = summary_p - blue;
    //         lightblue = other * (c4 + c5);
    //         summary_price = blue + lightblue;

    //         Console.WriteLine(
    //         $"1) {summary_p}, {min_wall}, {blue}, {lightblue}, {summary_price}, {other}"
    //     );
    //         return summary_price;
    //     }
        
    //     blue = l * c1;
    //     extra_wall = l - min_wall;
    //     extra_wall_price = extra_wall * c2;
    //     tmp_need = summary_p - min_wall;
        
    //     if (extra_wall < tmp_need)
    //     {
    //         red = extra_wall * c3;
    //         lightblue = (summary_p - l) * (c4 + c5);
    //         summary_price = blue + red + lightblue;
    //         Console.WriteLine(
    //         $"2) {summary_p}, {min_wall}, {blue}, {lightblue}, {summary_price}, {extra_wall}, {extra_wall_price}, {tmp_need}, {red}"
    //     );
    //         return summary_price;
    //     }

    //     red = extra_wall * c3;
    //     extra_wall_2 = tmp_need - extra_wall;
    //     extra_wall_2_price = extra_wall_2 * c6;
    //     summary_price = blue + red + extra_wall_2_price;
    //     Console.WriteLine(
    //         $"3) {summary_p}, {min_wall}, {blue}, {summary_price}, {extra_wall}, {extra_wall_price}, {tmp_need}, {red}, {extra_wall_2}, {extra_wall_2_price}"
    //     );
    //     return summary_price;
    // }
}
