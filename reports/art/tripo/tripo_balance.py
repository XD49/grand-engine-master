"""Print the Tripo credit balance (read-only, free). Run: python reports/art/tripo/tripo_balance.py"""
import asyncio, sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from tripo_common import client


async def main():
    async with client() as c:
        b = await c.get_balance(); print("BALANCE", b.balance, "FROZEN", b.frozen)

asyncio.run(main())
