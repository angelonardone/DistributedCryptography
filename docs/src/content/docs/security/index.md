---
title: How your data is protected
description: The algorithms that protect your wallet, your files and your messages - Argon2id, AES-256-GCM, BIP 39 and public-key encryption.
---

We use well-known, widely trusted algorithms, and the security of the Bitcoin network itself. Nothing here is
home-made cryptography that you have to take on faith: the code is
[public](https://github.com/angelonardone/DistributedCryptography).

## Your password

Your password is hashed with **Argon2id**, with a 128-bit salt, 8 degrees of parallelism, 10 iterations and
**640 MiB of memory**.

As a reference,
[OWASP](https://github.com/OWASP/CheatSheetSeries/blob/master/cheatsheets/Password_Storage_Cheat_Sheet.md)
recommends a minimum of 19 MiB of memory, 2 iterations and 1 degree of parallelism. The much higher cost makes
guessing passwords slow and expensive for an attacker. It is also why opening a wallet takes a few seconds.

A strong algorithm does not rescue a weak password. Choose a long one.

## Your master key

- The master key of your wallet is created from your words with the **BIP 39** standard. Your password takes
  part in it as the BIP 39 passphrase, so the words alone are not enough to rebuild the wallet.
- On disk, the master key is encrypted with **AES-256-GCM**. The 256-bit key comes from the Argon2id hash of
  your password. A 128-bit authentication tag guarantees that the encrypted key has not been changed.
- The master key is decrypted only for the moment it is needed (opening the wallet, signing a payment) and is
  then discarded. Every payment asks for your password again.

## Advance Brain Wallet

The key of an [Advance Brain Wallet](/wallet/advance-brain-wallet/) is calculated from the phrase, the date and
the number, and from nothing else:

- The phrase goes through **Argon2id** with 640 MiB of memory, 10 iterations and 8 degrees of parallelism. The
  date and the number are the salt of that calculation.
- The result, together with the date and the number, is hashed with SHA-512 into a 512-bit seed. That seed makes
  a standard BIP 32 master key, and the wallet is a normal BIP 84 (native SegWit) wallet (BIP 86, Taproot, for a
  wallet created before the next release).

Nothing random takes part: the same three things always give the same wallet. That is what lets you build it
again from memory, and it is also why the wallet is exactly as strong as what you chose.

## Separate keys for separate jobs

Your wallet derives a different key for each purpose: your bitcoin, logging in, chat, groups, your local files,
the HSM. They all come from the same master key, so one backup covers them all, but a key used in one place
tells nothing about the others.

## Your data on disk

Each piece of data (notes, passwords, contacts, groups, chat history) is encrypted with its **own random
256-bit key**, using **AES-GCM** with a 128-bit authentication tag. That key is in turn locked with a key of
your wallet. Each item is protected and tamper-evident on its own.

## Files

A **new random 256-bit key** is created for every file and locked with the public key of the person who may
open it (you, for your own files). The content is encrypted in pieces of 64 KiB with **AES-256-GCM**. The
original file name is encrypted with the content.

When a file is opened, everything is checked. A file is rejected, and nothing is written, if:

- any byte of it was changed,
- pieces were reordered, repeated or removed,
- it was cut short or extended,
- it was encrypted for another wallet.

Memory use does not depend on the size of the file, so there is no size limit in the format.

## Messages between users

Chat messages, invitations and everything the members of a group send each other are **encrypted on the
sender's computer with the public key of the person who must read them**. The servers and relays in between
carry data they cannot read. See [What our servers can see](/security/privacy/).

## Sharing a secret

[Consensus Backup](/groups/consensus-backup/), the [Time-Encrypted Vault](/groups/time-encrypted-vault/) and
[Split a secret](/offline/split-a-secret/) use **Shamir's secret sharing**: a secret is divided into shares, a
minimum number of shares rebuilds it, and any smaller number reveals nothing at all.

Consensus Backup and the Time-Encrypted Vault split the wallet **seed** with
[codex32 (BIP93)](https://github.com/bitcoin/bips/blob/master/bip-0093.mediawiki), the Bitcoin standard for
Shamir sharing of a seed: every share has a strong checksum, so a damaged or wrong share is detected. A Ruby
wallet splits its seed on Ruby itself. *Split a secret* keeps the general Shamir sharing, for any text. All the
standards the wallet uses are listed in [Bitcoin standards](/security/standards/).

## What you have to do

The algorithms do their part. These are yours:

- **Keep your words and your password, in different places.** Without both, nobody can restore the wallet from
  the words: not you, and not us.
- **Back up your wallet folder.** It holds your encrypted notes, files and passwords.
- **Protect the computer.** Software running on your computer with your permissions can see what you see. Keep
  the system up to date and do not install the wallet on a machine you do not trust.
- **Do not expose the application to the internet** unless you know how to protect it. See
  [IIS (web app)](/install/iis/) and [HSM](/offline/hsm/).
