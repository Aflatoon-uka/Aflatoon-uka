import 'package:flutter/material.dart';

class DashboardScreen extends StatelessWidget {
  const DashboardScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: const Color(0xFFF8F9FA),
      appBar: AppBar(
        backgroundColor: Colors.white,
        elevation: 0,
        title: const Text(
          'ApexPOS',
          style: TextStyle(color: Color(0xFF021064), fontWeight: FontWeight.bold),
        ),
        actions: [
          IconButton(
            icon: const Icon(Icons.notifications_none, color: Color(0xFF454651)),
            onPressed: () {},
          ),
          IconButton(
            icon: const Icon(Icons.account_circle_outlined, color: Color(0xFF454651)),
            onPressed: () {},
          ),
        ],
      ),
      body: SingleChildScrollView(
        padding: const EdgeInsets.all(20),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            const Text(
              'Store Overview',
              style: TextStyle(fontSize: 24, fontWeight: FontWeight.bold, color: Color(0xFF021064)),
            ),
            const SizedBox(height: 20),
            _buildCriticalAlert(),
            const SizedBox(height: 20),
            _buildStatCard('Gross Revenue', '$12,840', '12.5%', true),
            const SizedBox(height: 16),
            Row(
              children: [
                Expanded(child: _buildSmallStatCard('142', 'Transactions', Icons.receipt_long_outlined)),
                const SizedBox(width: 16),
                Expanded(child: _buildSmallStatCard('$89.5', 'Avg Ticket', Icons.confirmation_number_outlined)),
              ],
            ),
            const SizedBox(height: 24),
            const Text(
              'Inventory Status',
              style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold),
            ),
            const SizedBox(height: 16),
            _buildInventoryItem('Air Zoom Runner', '8 in stock', '$120.00', 'PREMIUM'),
            _buildInventoryItem('Classic Denim', '2 in stock', '$85.00', 'REFILL REQ.'),
          ],
        ),
      ),
      bottomNavigationBar: BottomNavigationBar(
        type: BottomNavigationBarType.fixed,
        selectedItemColor: const Color(0xFF021064),
        unselectedItemColor: const Color(0xFF767682),
        items: const [
          BottomNavigationBarItem(icon: Icon(Icons.analytics_outlined), label: 'TRACKING'),
          BottomNavigationBarItem(icon: Icon(Icons.notifications_outlined), label: 'ALERTS'),
          BottomNavigationBarItem(icon: Icon(Icons.description_outlined), label: 'SUMMARY'),
          BottomNavigationBarItem(icon: Icon(Icons.history), label: 'HISTORY'),
        ],
      ),
    );
  }

  Widget _buildCriticalAlert() {
    return Container(
      padding: const EdgeInsets.all(16),
      decoration: BoxDecoration(
        color: const Color(0xFFFFDAD6),
        borderRadius: BorderRadius.circular(12),
      ),
      child: Row(
        children: [
          const Icon(Icons.inventory_2_outlined, color: Color(0xFFBA1A1A)),
          const SizedBox(width: 12),
          const Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text('Critical Low Stock', style: TextStyle(fontWeight: FontWeight.bold, color: Color(0xFF410002))),
                Text('3 items reaching depletion levels', style: TextStyle(color: Color(0xFF410002))),
              ],
            ),
          ),
          const Icon(Icons.chevron_right, color: Color(0xFF410002)),
        ],
      ),
    );
  }

  Widget _buildStatCard(String title, String value, String trend, bool isPositive) {
    return Container(
      padding: const EdgeInsets.all(20),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(16),
        border: Border.all(color: const Color(0xFFE1E3E4)),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text(title, style: const TextStyle(color: Color(0xFF454651))),
          const SizedBox(height: 8),
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Text(value, style: const TextStyle(fontSize: 32, fontWeight: FontWeight.bold, color: Color(0xFF021064))),
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
                decoration: BoxDecoration(
                  color: const Color(0xFF62FAE3).withOpacity(0.2),
                  borderRadius: BorderRadius.circular(100),
                ),
                child: Text(trend, style: const TextStyle(color: Color(0xFF006B5F), fontWeight: FontWeight.bold)),
              ),
            ],
          ),
        ],
      ),
    );
  }

  Widget _buildSmallStatCard(String value, String label, IconData icon) {
    return Container(
      padding: const EdgeInsets.all(16),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(16),
        border: Border.all(color: const Color(0xFFE1E3E4)),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Icon(icon, color: const Color(0xFF006B5F)),
          const SizedBox(height: 12),
          Text(value, style: const TextStyle(fontSize: 20, fontWeight: FontWeight.bold)),
          Text(label, style: const TextStyle(color: Color(0xFF454651), fontSize: 12)),
        ],
      ),
    );
  }

  Widget _buildInventoryItem(String name, String stock, String price, String status) {
    return Container(
      margin: const EdgeInsets.only(bottom: 12),
      padding: const EdgeInsets.all(12),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: const Color(0xFFE1E3E4)),
      ),
      child: Row(
        children: [
          Container(
            width: 48,
            height: 48,
            decoration: BoxDecoration(
              color: const Color(0xFFF3F4F5),
              borderRadius: BorderRadius.circular(8),
            ),
          ),
          const SizedBox(width: 12),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(name, style: const TextStyle(fontWeight: FontWeight.bold)),
                Text(stock, style: const TextStyle(color: Color(0xFF454651), fontSize: 12)),
              ],
            ),
          ),
          Column(
            crossAxisAlignment: CrossAxisAlignment.end,
            children: [
              Text(price, style: const TextStyle(fontWeight: FontWeight.bold)),
              Text(status, style: TextStyle(color: status == 'PREMIUM' ? const Color(0xFF006B5F) : const Color(0xFFBA1A1A), fontSize: 10, fontWeight: FontWeight.bold)),
            ],
          ),
        ],
      ),
    );
  }
}
