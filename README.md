# Block Out! Color Sort Puzzle - Replica

## 1. Bạn chọn game nào, và vì sao?
Mình chọn làm lại **Block Out! Color Sort Puzzle**.

**Lý do chọn:** đơn giản là thấy luật chơi nó rõ ràng, nhìn cái hiểu ngay đỡ phải ngồi "vẽ hươu vẽ vượn", với cả trước đây mình cũng từng làm một con game dạng grid rồi nên thấy quen tay, nghĩ bụng "chắc cũng gánh được" — đỡ rủi ro hơn là nhảy sang thể loại hoàn toàn mới.

## 2. Bạn làm được gì, chưa làm được gì?
**Làm được:**
- Hoàn thiện core gameplay loop: đọc dữ liệu màn từ ScriptableObject (`LevelData`), tự sinh lưới, tường, block nhiều hình dạng và cổng theo màu/độ rộng.
- Điều khiển kéo thả block bằng chuột, xử lý va chạm không đi xuyên tường/block khác và thả ra tự snap về đúng ô.
- Tách tương đối rõ phần logic (`GameState`, `GameRule`) với hiển thị, kiểm tra đúng điều kiện thoát cổng (đúng màu, vừa chiều rộng cổng, không bị chắn đường).
- Vòng chơi cơ bản: đồng hồ đếm ngược, điều kiện thắng/thua, chơi lại, chuyển màn và camera tự căn theo kích thước bàn.

**Chưa làm được:**
- **Chưa có cách check solvable:** hiện mình tự xếp màn rồi tự chơi thử bằng tay để chắc chắn qua được, chứ chưa có thuật toán kiểm tra tự động xem màn có bị kẹt không.
- **Chưa có cách check data level sai:** vì nhập tay tọa độ trong Inspector nên nếu lỡ đặt block đè lên nhau, đè tường, lệch khỏi lưới hay thiếu cổng cùng màu thì chưa có bước kiểm tra báo lỗi sẵn.
- **Chưa có âm thanh và phần polish:** mới dừng ở mức chơi được logic, chưa có SFX/BGM, đồ họa mới dùng khối cơ bản, chưa có animation trượt qua cổng hay hiệu ứng (juice) lúc tương tác.

## 3. Màn 5 khó hơn màn 1 ở chỗ nào? Bạn tăng độ khó bằng cách nào?
Mình tăng độ khó dần qua việc mở rộng bàn từ 5x5 lên 6x6, tăng số lượng block & màu, thêm tường chắn tạo hành lang hẹp, dùng hình dạng khối khó xoay xở hơn và giảm dần thời gian:

- **Màn 1 (5x5, 120s):** Màn làm quen không có tường chắn, chỉ có 4 khối vuông 2x2 ở 4 góc gần cổng để người chơi hiểu cách kéo và ăn cổng.
- **Màn 2 (5x5, 105s):** Thêm 1 tường chắn ở giữa bàn và đặt các khối thanh 1x2 xa cổng cùng màu hơn, bắt đầu phải đẩy né nhau thay vì kéo thẳng.
- **Màn 3 (5x5, 95s):** Tăng lên 5 khối với 2 tường chắn, bắt đầu có khối chữ L và nhiều khối dùng chung một cổng màu nên dễ bị chắn đường nhau.
- **Màn 4 (6x6, 90s):** Mở rộng bàn lên 6x6 với 6 khối đa dạng hơn (thanh 1x3, vuông 2x2, chữ L) cùng các cổng độ rộng khác nhau (1–3 ô), đòi hỏi mở đường theo thứ tự.
- **Màn 5 (6x6, 85s):** Bàn đông và chật nhất với 8 khối (5 màu, có thêm khối chữ T), 3 tường tạo hành lang hẹp cùng thời gian ngắn nhất nên đi sai thứ tự là rất dễ kẹt hoặc hết giờ.

## 4. Nếu có thêm 1 tuần, bạn làm gì trước tiên?
1. **Polish lại game:** thêm âm thanh (SFX/BGM), làm lại art và UI cho chỉnh chu hơn, thêm animation (nhất là lúc block trượt ra khỏi cổng) và hiệu ứng (juice) cho cảm giác kéo thả đã tay hơn.
2. **Thêm mechanic mới:** bổ sung các yếu tố như **frozen block** hoặc **frozen gate** để các màn sau có điểm mới, đỡ bị lặp lại.
3. **Làm editor tạo màn:** làm một tool đơn giản để xếp màn trực quan hơn (kiêm luôn check lỗi data đầu vào), đỡ phải ngồi gõ tọa độ tay trong Inspector.
4. **Làm solver:** viết bộ check tự động để xác nhận màn mới tạo có giải được không và ước lượng độ khó dựa trên số nước đi.
