# Block Out! Color Sort Puzzle - Replica

## 1. Bạn chọn game nào, và vì sao?
Mình chọn làm lại **Block Out! Color Sort Puzzle**.

**Lý do chọn:** Luật chơi rõ ràng, dễ hiểu ngay từ đầu nên dễ bám theo để làm đúng trọng tâm. Ngoài ra trước đây mình cũng từng làm qua một game dạng lưới (grid) rồi nên khá quen cách làm, tự tin hoàn thành được bản chơi hoàn chỉnh trong thời gian có hạn.

## 2. Bạn làm được gì, chưa làm được gì?
**Làm được:**
- Tạo bàn chơi từ dữ liệu từng màn: tự sinh lưới ô, tường chắn, các khối nhiều hình dạng và cổng theo màu/độ rộng.
- Kéo thả khối bằng chuột, không đi xuyên tường hay khối khác, thả tay ra thì tự căn về đúng ô.
- Tách riêng phần xử lý luật chơi với phần hiển thị, kiểm tra đúng điều kiện ăn cổng (đúng màu, vừa chiều rộng cổng và không bị chắn đường).
- Đủ vòng chơi cơ bản: đếm ngược thời gian, thắng/thua, chơi lại, qua màn tiếp theo.

**Chưa làm được:**
- **Chưa có cách kiểm tra màn có giải được không (solvable):** Hiện tại mình tự xếp màn rồi tự chơi thử bằng tay để chắc chắn qua được, chứ chưa có cách kiểm tra tự động.
- **Chưa có bước kiểm tra lỗi dữ liệu màn:** Vì nhập tọa độ tay nên nếu lỡ đặt khối đè lên nhau, đè vào tường, lệch khỏi bàn hay thiếu cổng cùng màu thì chưa tự báo lỗi.
- **Chưa có âm thanh và phần hoàn thiện hình ảnh:** Hiện mới dừng ở mức chơi được, chưa có nhạc nền/hiệu ứng âm thanh, đồ họa mới dùng khối cơ bản, chưa có chuyển động lúc khối trượt qua cổng hay các hiệu ứng đi kèm.

## 3. Màn 5 khó hơn màn 1 ở chỗ nào? Bạn tăng độ khó bằng cách nào?
Mình tăng độ khó dần bằng cách mở rộng bàn từ 5x5 lên 6x6, thêm số lượng khối và màu, đặt thêm tường tạo lối đi hẹp, dùng hình dạng khối khó xoay xở hơn và giảm dần thời gian:

- **Màn 1 (5x5, 120s):** Màn làm quen không có tường chắn, chỉ có 4 khối vuông 2x2 nằm sẵn ở 4 góc gần cổng để người chơi hiểu cách kéo và ăn cổng.
- **Màn 2 (5x5, 105s):** Thêm 1 tường chắn ở giữa bàn và đặt các khối thanh 1x2 xa cổng cùng màu hơn, bắt đầu phải đẩy né nhau thay vì kéo thẳng.
- **Màn 3 (5x5, 95s):** Tăng lên 5 khối với 2 tường chắn, bắt đầu có khối chữ L và nhiều khối dùng chung một cổng màu nên dễ chắn đường nhau.
- **Màn 4 (6x6, 90s):** Mở rộng bàn lên 6x6 với 6 khối đa dạng hơn (thanh 1x3, vuông 2x2, chữ L) cùng các cổng độ rộng khác nhau (1–3 ô), đòi hỏi phải mở đường theo thứ tự.
- **Màn 5 (6x6, 85s):** Bàn đông và chật nhất với 8 khối (5 màu, thêm khối chữ T), 3 tường tạo lối đi hẹp cùng thời gian ngắn nhất nên đi sai thứ tự rất dễ kẹt hoặc hết giờ.

## 4. Nếu có thêm 1 tuần, bạn làm gì trước tiên?
1. **Polish lại game:** Thêm âm thanh, làm lại đồ họa và giao diện cho gọn đẹp hơn, thêm animation (nhất là lúc khối trượt qua cổng) và các hiệu ứng tương tác để chơi mượt hơn.
2. **Thêm mechanic mới:** Bổ sung thêm các yếu tố như khối đóng băng (frozen block) hoặc cổng đóng băng (frozen gate) để các màn sau mới mẻ hơn, đỡ bị lặp lại.
3. **Làm editor tạo màn:** Làm công cụ đơn giản để xếp màn trực quan hơn và kiểm tra luôn lỗi dữ liệu, đỡ phải nhập tọa độ tay.
4. **Làm solver:** Viết công cụ tự kiểm tra xem màn vừa tạo có giải được không.
