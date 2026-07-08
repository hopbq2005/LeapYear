// Trong phần này, chúng ta sẽ phát triển một ứng dụng nhằm kiểm tra xem một năm có phải là năm nhuận hay không.

// Ứng dụng cho phép người dùng nhập vào một năm, sau đó sẽ đưa ra thông báo là năm đó là năm nhuận hay không phải là năm nhuận.

// Năm nhuận là một năm đặc biệt, được cộng thêm một ngày để giữ cho lịch được đồng bộ với lịch thiên văn.

// Cách xác định năm nhuận: Những năm chia hết cho 4 là năm nhuận, ngoại trừ những năm chia hết cho 100 mà không chia hết cho 400.

// Từ đó, có thể rút gọn thành các quy tắc xác định năm nhuận:

// Những năm chia hết cho 4 mà không chia hết for 100 là năm nhuận

// Những năm chia hết for 100 mà không chia hết for 400 thì KHÔNG PHẢI là năm nhuận

// Những năm chia hết đồng thời for 100 và 400 là năm nhuận 

public class Program
{
    public static void Main(string[] args)
    {
        int year;
        bool isLeapYear = false;

        Console.WriteLine("Enter a year: ");
        year = Convert.ToInt32(Console.ReadLine());

        if (year % 4 == 0)
            {
                if (year % 100 == 0)
                {
                    if (year % 400 == 0)
                    {
                        isLeapYear = true;
                    }
                }
                else
                {
                    isLeapYear = true;
                }
            }

        if (isLeapYear)
        {
            Console.WriteLine("{0} is a leap year", year);
        }
        else
        {
            Console.WriteLine("{0} is NOT a leap year", year);
        }
    }  
} 
