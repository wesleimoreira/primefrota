using Application.DTOs.Admin;
using Application.Interfaces;
using Microsoft.Extensions.Configuration;
using QRCoder;

namespace Infrastructure.Services {
    public class PixService(IConfiguration configuration) : IPixService {
        private string Chave  => configuration["Pix:Chave"]  ?? throw new InvalidOperationException("Pix:Chave não configurada.");
        private string Nome   => configuration["Pix:Nome"]   ?? throw new InvalidOperationException("Pix:Nome não configurado.");
        private string Cidade => configuration["Pix:Cidade"] ?? throw new InvalidOperationException("Pix:Cidade não configurada.");
        private const string Gui = "br.gov.bcb.pix";

        public PixResponseDto Gerar(decimal valor, string descricao) {
            string payload   = MontarPayload(valor, descricao);
            string qrBase64  = GerarQrCode(payload);
            return new PixResponseDto(payload, qrBase64);
        }

        private string MontarPayload(decimal valor, string descricao) {
            string nome   = Truncar(Nome.ToUpperInvariant(), 25);
            string cidade = Truncar(Cidade.ToUpperInvariant(), 15);
            string desc   = Truncar(descricao, 50);
            string txid   = "***";

            string merchant = Tlv("00", Gui) + Tlv("01", Chave) + Tlv("02", desc);
            string addf     = Tlv("05", txid);

            string body =
                Tlv("00", "01") +
                Tlv("26", merchant) +
                Tlv("52", "0000") +
                Tlv("53", "986") +
                Tlv("54", valor.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)) +
                Tlv("58", "BR") +
                Tlv("59", nome) +
                Tlv("60", cidade) +
                Tlv("62", addf) +
                "6304";

            string crc = Crc16(body).ToString("X4");
            return body + crc;
        }

        private static string Tlv(string id, string value) =>
            $"{id}{value.Length:D2}{value}";

        private static string Truncar(string s, int max) =>
            s.Length <= max ? s : s[..max];

        private static ushort Crc16(string payload) {
            ushort crc = 0xFFFF;
            foreach (char c in payload) {
                crc ^= (ushort)(c << 8);
                for (int i = 0; i < 8; i++)
                    crc = (crc & 0x8000) != 0 ? (ushort)((crc << 1) ^ 0x1021) : (ushort)(crc << 1);
            }
            return crc;
        }

        private static string GerarQrCode(string payload) {
            using var qrGenerator = new QRCodeGenerator();
            using QRCodeData qrData = qrGenerator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.M);
            using var qrCode = new PngByteQRCode(qrData);
            byte[] pngBytes = qrCode.GetGraphic(6);
            return Convert.ToBase64String(pngBytes);
        }
    }
}
