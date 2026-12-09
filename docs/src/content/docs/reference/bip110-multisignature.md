---
title: BIP-110 and multisignature groups
description: Why the BIP-110 rules of the BLAKE2b fork would limit the size of Taproot multisignature groups, which groups are affected, and what we are considering.
---

[BIP-110](https://bips.dev/110/) is a set of temporary "reduced data" rules. Bitcoin did not adopt them, but the
[Bitcoin BLAKE2b fork (BTCB2)](/reference/bitcoin-blake2b-fork/) enforces them until September 2027. One of these
rules limits how large a **Taproot multisignature group** can be. This page explains that limit.

**On Bitcoin nothing changes:** every group size described in this documentation works.

## The rule

A Taproot address can hold a tree of scripts. To spend with one of them, the transaction includes a *control
block*: the path from that script to the root of the tree, 32 bytes for every level, plus 33 bytes. BIP-110 makes
control blocks larger than **257 bytes** invalid. That allows **7 levels**, so a tree of at most **128 scripts**.

## Why it matters for our groups

The Taproot [Multi Signature Wallet](/groups/multi-signature/) and [Delegated Multi Signature Wallet](/groups/delegated-multisignature/)
(deprecated from the next release) put **one script for every combination of K signers** in the tree, and so do the two Advanced (MuSig2) groups. Today
a group can have up to 2000 combinations (500 in the Advanced ones), an 11-level tree. Under BIP-110, groups with
**128 combinations or fewer** could pay with every combination. The tree is balanced: with 129 to 255 combinations
only the ones at level 7 still work (256 minus the number of combinations), and with 256 or more none does.
[How large can a group be?](/groups/group-sizes/) has every group size.

| Group | Combinations | Under BIP-110 |
|---|---|---|
| 2 of 3, 3 of 5, 5 of 7 | 3, 10, 21 | Works |
| 3 of 10 | 120 | Works |
| 2 of 16 | 120 | Works |
| 4 of 9, 5 of 9 | 126 | Works |
| 2 of 17 | 136 | 120 of the 136 combinations |
| 3 of 11 | 165 | 91 of the 165 combinations |
| 4 of 10 | 210 | 46 of the 210 combinations |
| 5 of 10 | 252 | 4 of the 252 combinations |
| 3 of 12 | 220 | 36 of the 220 combinations |
| 4 of 11 | 330 | Does not work |

In a Multi Signature Wallet, N counts everybody, the creator included. In a Delegated Multi Signature Wallet, N counts the members
without the owner.

What it means in practice:

- **Multi Signature Wallet** pays only with its scripts. In a group above 128 combinations some sets of K signers
  (above 255, all of them) could not spend coins it received on BTCB2 after the split. Which ones depends on the order
  of the keys.
- **Delegated Multi Signature Wallet**: the owner still pays alone, without scripts. The members' K-of-N payments would have
  the same limit.
- **Advanced Delegated** and **Advanced Multi Signature** (MuSig2): the owner alone, and everybody together in the
  Advanced Multi Signature, pay without scripts and are not affected. The signing rooms of K signers have the same
  limit.
- The native SegWit groups of the next release, [Multi Signature Wallet](/groups/multisig/),
  [Delegated Multi Signature Wallet](/groups/delegated/) and [Time-Encrypted Vault](/groups/vault/), do not use
  Taproot trees and are not affected: BIP-110 does not limit the size of a P2WSH script.
- **Coins received before the split** (8 August 2026) are exempt from all the BIP-110 rules.
- None of our scripts uses the other things BIP-110 forbids (`OP_IF` in Taproot scripts, outputs longer than 34
  bytes, the Taproot annex).

## What we are considering

The wallet does not support BTCB2 today. **We are considering a version of the multisignature groups that is
compatible with BIP-110**, for example:

- keeping the group at 128 combinations or fewer when compatibility is needed;
- for larger groups, a single script with every key of the group (K of N in one script). It makes payments larger,
  but it fits the rule.

If this matters to you, tell us on [GitHub](https://github.com/angelonardone/DistributedCryptography).

## Sources

- [BIP 110: Reduced Data Temporary Softfork](https://bips.dev/110/) (rule 5: control blocks larger than 257 bytes)
- [bip110.org](https://www.bip110.org/)
- [BIP110 code review for humans (Bitcoin Knots)](https://bitcoinknots.org/learn/bip110-code-walkthrough.html)
- [The BIP-110 proposal and its discussion (bitcoin/bips pull request 2017)](https://github.com/bitcoin/bips/pull/2017)
- [BIP341: Taproot](https://github.com/bitcoin/bips/blob/master/bip-0341.mediawiki) (the control block)
