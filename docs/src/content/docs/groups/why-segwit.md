---
title: Why SegWit, and why Taproot is deprecated
description: Since version 1.030 new wallets are BIP84 (native SegWit, bc1q) and the groups are native P2WSH scripts. Why, what happens to Taproot wallets and groups, and how to move their funds.
---

:::note[Version 1.030]
Everything on this page comes with version 1.030 of the application.
:::

## What changes

| | Up to version 1.025 | Since version 1.030 |
|---|---|---|
| A new wallet | BIP86, Taproot (addresses `bc1p…`) | **BIP84, native SegWit** (addresses `bc1q…`, keys `m/84'/…`) |
| [Multi Signature Wallet](/groups/multisig/) | the Taproot one, or the Legacy one (P2SH-P2WSH, addresses `3…`) | **native P2WSH** (addresses `bc1q…`), the classic multisignature of the [BIP48](https://github.com/bitcoin/bips/blob/master/bip-0048.mediawiki) standard |
| [Delegated Multi Signature Wallet](/groups/delegated/) | Taproot | **native P2WSH** |
| [Time Encrypted Vault](/groups/vault/) | Taproot | **native P2WSH** |
| Advanced (MuSig2) wallets | Taproot | no SegWit version: MuSig2 exists only in Taproot |

On the test networks the addresses start with `tb1q` (TestNet) and `bcrt1q` (RegTest).

**Taproot is deprecated.** That means:

- You can no longer **create** a Taproot group, or a BIP86 software or Ruby wallet (for Trezor and Jade, BIP86 is
  still offered, marked deprecated). *Create Smart Group* offers only the new types.
- Your existing Taproot wallets and groups keep working: they **open, receive and spend** as before, so you can move
  their funds whenever you want. In the app their names end with *(Taproot, deprecated)*.
- Nothing is deleted. The Taproot pages are kept under **Deprecated (Taproot)** in this documentation.

## Why

### A Taproot address shows its public key

A Taproot address (`bc1p…`) is not a hash. Its 32 bytes **are** a public key. From the moment the address
receives its first payment, that key is on the blockchain, and it stays there for as long as the coins are not
moved. Whoever can calculate the private key of a public key can spend the coins, with one signature. In a Taproot
group this is true too: the scripts of the members are hidden in a tree, but the address itself is a key, and that
key can always sign alone.

A native SegWit address (`bc1q…`, P2WPKH for a wallet, P2WSH for a group) holds only a **hash** of the key or of
the script. The keys appear on the blockchain only when the coins are spent, and the payment is in a block a few
minutes later. As long as the wallet uses a new address for every payment (this application does), the coins
waiting on an address never have a public key on the blockchain.

### Why now

Bitcoin's keys use the elliptic curve secp256k1. Nothing public breaks it: no paper, no code. But in December
2026:

- the US National Security Agency asked to move away from elliptic curves other than P-384 and P-521, and US and UK
  agencies said that new results affect the security of some cryptography in use, without an immediate threat;
- Anthropic and OpenAI said, in a joint statement, that their unreleased models found weaknesses in some of the
  cryptography that protects the internet, without naming which;
- Bitcoin Core developers announced that post-quantum signatures are their top priority, with draft proposals
  expected around the end of January 2027.

None of this says that secp256k1 is broken. But a wallet that keeps its public keys out of sight costs little,
works with every Bitcoin wallet today, and is the step that Bitcoin developers themselves advise. We made it the
default instead of waiting.

### What it costs

For a personal wallet the difference is small: a payment that spends one coin is even a little smaller than with
Taproot, one that spends many coins a little larger. Group payments are larger than in Taproot, because the
script with the keys goes in the payment; see the sizes in
[How large can a group be?](/groups/group-sizes/#the-segwit-groups).
In exchange, the groups are plain scripts that any wallet with descriptors understands (Bitcoin Core, Sparrow).

### What comes back later

The Taproot work is kept. Bitcoin's developers are discussing new output types that keep Taproot's tree of
scripts without the exposed key, such as
[BIP-360 (Pay to Merkle Root)](https://github.com/bitcoin/bips/blob/master/bip-0360.mediawiki), together with
post-quantum signatures. If one of them is adopted by Bitcoin, our plan is to bring the Taproot groups back on it.

## A new wallet is a new user

The keys of a BIP84 wallet are different from those of a BIP86 wallet, **even with the same words and password**:

- **The bitcoin is not there.** Restoring your words as BIP84 gives an empty wallet; your Taproot coins stay on
  the BIP86 wallet.
- **Online it is another user.** Your [anonymous user name](/online/) comes from the keys of the wallet, so a
  BIP84 wallet logs in as a new user: it has no contacts and no groups yet. Invite your contacts again, and
  create the groups again with the new types.

## Move your funds out of Taproot

You do not have to hurry: deprecated wallets and groups keep spending. When you want to move:

1. Create a new wallet (it is BIP84), or restore your words choosing the wallet type **BIP84 (native Segwit)**.
2. Open the old wallet. If you only have its words, restore them choosing the wallet type
   **BIP86 (Taproot, deprecated)** (see [Restore a wallet](/wallet/restore/)).
3. In the old wallet click **Send** and pay the whole balance to a receiving address of the new wallet.
4. For a Taproot group, the members pay the group's balance to the address of a new group of the new type, as any
   other payment of the group.

## Hardware keys

A new [Ruby](/wallet/ruby/) wallet is BIP84 too (Ruby firmware ruby-1.0.6), and Ruby signs every native SegWit
group: Multi Signature, Delegated and the Time Encrypted Vault. [Trezor](/hardware-keys/trezor/) and
[Jade](/hardware-keys/jade/) can create BIP84 wallets and sign the Multi Signature Wallet (not confirmed yet with the
native version); the new Delegated group and
vault work with software wallets and Ruby only, for now.
